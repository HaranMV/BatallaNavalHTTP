using BatallaNaval.DTOs;
using BatallaNaval.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace BatallaNaval.Services
{
    public class BatallaService
    {
        private readonly HttpListener servidor;
        private readonly JuegoService juegoService = new JuegoService();
        private readonly MesaService mesaService;
        Salas salas = new Salas();
        private bool activo;

        public event Action<string>? OnLog;

        public BatallaService()
        {
            servidor = new HttpListener();
            //servidor.Prefixes.Add("http://localhost:8080/batalla/");
            servidor.Prefixes.Add("http://+:8080/batalla/");
            mesaService = new MesaService(juegoService);
        }

        public void Iniciar()
        {
            servidor.Start();
            activo = true;

            Thread hiloPrincipal = new Thread(EscucharPeticiones)
            {
                IsBackground = true,
            };
            hiloPrincipal.Start();

            //OnLog?.Invoke("Servidor iniciado en http://localhost:8080/batalla/");
            OnLog?.Invoke("Servidor iniciado en http://*:8080/batalla/");
        }

        public void EscucharPeticiones()
        {
            while (activo)
            {
                try
                {
                    var context = servidor.GetContext();
                    Thread hiloPeticion = new Thread(() => ProcesarPeticion(context))
                    {
                        IsBackground = true,
                    };
                    hiloPeticion.Start();
                }
                catch (HttpListenerException ex)
                {

                    OnLog?.Invoke($"Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    OnLog?.Invoke($"Error inesperado: {ex.Message}");
                }
            }
        }

        public void ProcesarPeticion(HttpListenerContext context)
        {
            var request = context.Request;
            var response = context.Response;
            try
            {
                if (request.HttpMethod == "GET" && request.RawUrl == "/batalla/")
                {
                    ServirArchivo(response, "index.html", "text/html");
                }
                else if (request.HttpMethod == "GET" && request.Url?.AbsolutePath.StartsWith("/batalla/Sounds/") == true)
                {
                    ServirSonido(request, response);
                }
                else if (request.HttpMethod == "POST" && request.RawUrl == "/batalla/registrar")
                {
                    RegistrarJugador(request, response);
                }
                else if (request.HttpMethod == "POST" && request.RawUrl == "/batalla/disparar")
                {
                    Disparar(request, response);
                }
                else if (request.HttpMethod == "POST" && request.RawUrl == "/batalla/colocarBarcos")
                {
                    ColocarBarcos(request, response);
                }
                else if (request.HttpMethod == "GET" && request.Url?.AbsolutePath == "/batalla/esperarTurno")
                {
                    EsperarTurno(request, response);
                }
                else
                {
                    response.StatusCode = 404;
                }
            }
            catch (Exception ex)
            {

                OnLog?.Invoke($"Error: {ex.Message}");
                response.StatusCode = 500;
            }
            finally
            {
                response.Close();
            }

        }

        private void ServirSonido(HttpListenerRequest request, HttpListenerResponse response)
        {
             string nombreArchivo = Path.GetFileName(request.Url?.AbsolutePath ?? "");
            ServirArchivo(response, Path.Combine("Sounds", nombreArchivo), "audio/wav");
        }

        public void RegistrarJugador(HttpListenerRequest request, HttpListenerResponse response)
        {
            var usuario = LeerJson<RegistrarDTO>(request);
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.Id))
            {
                response.StatusCode = 400;
                return;
            }
            Sala sala;
            lock (salas)
            {
                sala = salas.SolicitarSala(usuario.Nombre, usuario.Id);
                mesaService.IniciarPreparacionSiCorresponde(sala);
            }
            OnLog?.Invoke($"{usuario.Nombre} entro a la sala #{sala.Numero}");
            RegresarTablero(response, sala, usuario.Id);
        }

        public void ColocarBarcos(HttpListenerRequest request, HttpListenerResponse response)
        {
            var datos = LeerJson<ColocarBarcosDTO>(request);
            if (datos == null || string.IsNullOrWhiteSpace(datos.Id))
            {
                response.StatusCode = 400;
                return;
            }

            var sala = salas.SolicitarSala(datos.Id);
            if (sala == null)
            {
                response.StatusCode = 404;
                return;
            }

            string jugador = sala.IdJugador1 == datos.Id ? "J1" : "J2";
            bool correcto;
            lock (sala)
            {
                mesaService.IniciarPreparacionSiCorresponde(sala);
                correcto = juegoService.ColocarBarcos(sala.Juego, jugador, datos.Barcos);
                if (sala.Juego.Fase == "Jugando")
                {
                    mesaService.DetenerTimer(sala);
                }
            }
            if (!correcto)
            {
                response.StatusCode = 400;
                return;
            }

            OnLog?.Invoke($"Sala #{sala.Numero}: {NombreJugador(sala, jugador)} coloco sus barcos");
            RegresarTablero(response, sala, datos.Id);
        }

        public void Disparar(HttpListenerRequest request, HttpListenerResponse response)
        {
            var disparo = LeerJson<DisparoDTO>(request);
            if (disparo == null)
            {
                response.StatusCode = 400;
                return;
            }

            var sala = salas.SolicitarSala(disparo.Id);
            if (sala == null)
            {
                response.StatusCode = 404;
                return;
            }

            string jugador = sala.IdJugador1 == disparo.Id ? "J1" : "J2";
            bool correcto;
            lock (sala)
            {
                correcto = juegoService.Disparar(sala.Juego, jugador, disparo.Fila, disparo.Columna);
            }

            if (!correcto)
            {
                response.StatusCode = 400;
                return;
            }

            OnLog?.Invoke($"Sala #{sala.Numero}: {NombreJugador(sala, jugador)} disparo a {disparo.Fila},{disparo.Columna}");
            RegresarTablero(response, sala, disparo.Id);
        }

        public void RegresarTablero(HttpListenerResponse response, Sala sala, string idJugador)
        {
            lock (sala)
            {
                mesaService.IniciarPreparacionSiCorresponde(sala);
            }

            string jugador = sala.IdJugador1 == idJugador ? "J1" : "J2";
            string turno = sala.Juego.Turno;
            bool misBarcosColocados = jugador == "J1" ? sala.Juego.BarcosListosJ1 : sala.Juego.BarcosListosJ2;

            TableroDTO tablero = new TableroDTO
            {
                MiId = idJugador,
                MiNombre = NombreJugador(sala, jugador),
                Oponente = NombreJugador(sala, jugador == "J1" ? "J2" : "J1"),
                IdTurno = sala.Juego.Fase == "Jugando" ? (turno == "J1" ? sala.IdJugador1 : sala.IdJugador2) : "",
                MiTablero = mesaService.ConvertirTablero(sala.Juego, jugador, mostrarBarcos: true),
                TableroDisparos = mesaService.ConvertirTablero(sala.Juego, jugador, mostrarBarcos: false),
                TamañosBarcos = juegoService.ObtenerTamanosBarcos(),
                Fase = sala.Juego.Fase,
                SegundosRestantes = mesaService.ObtenerSegundosRestantes(sala),
                MisBarcosColocados = misBarcosColocados,
                Version = sala.Juego.Version,
                MensajeSuperior = $"Sala #{sala.Numero} {sala.Jugador1} vs {sala.Jugador2}",
                MensajeInferior = ObtenerMensajeInferior(sala, jugador)
            };

            if (sala.Juego.Terminado)
            {
                tablero.IdTurno = "";
                tablero.Terminado = true;
                tablero.MensajeSuperior = $"Sala #{sala.Numero} - Juego terminado";
                tablero.MensajeInferior = $"Ganador: {NombreJugador(sala, sala.Juego.Ganador ?? "")}";
            }

            string json = JsonSerializer.Serialize(tablero);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            response.ContentLength64 = buffer.Length;
            response.ContentType = "application/json";
            response.OutputStream.Write(buffer, 0, buffer.Length);
        }

        public string ObtenerMensajeInferior(Sala sala, string jugador)
        {
            if (!sala.EstaLlena) return "Eseprando a un oponente...";
            if (sala.Juego.Fase == "Colocando")
            {
                bool listo = jugador == "J1" ? sala.Juego.BarcosListosJ1 : sala.Juego.BarcosListosJ2;
                int segundosRestantes = mesaService.ObtenerSegundosRestantes(sala);
                return listo ? $"Barcos colocados. Esperando al oponente. Tiempo: {segundosRestantes}s" : $"Coloca tus barcos. Tiempo restante: {segundosRestantes}s";
            }
            if (sala.Juego.Fase == "Jugando") return $"Turno de {NombreJugador(sala, sala.Juego.Turno)}";
            return "Preparando partida";
        }

        private T? LeerJson<T>(HttpListenerRequest request)
        {
            byte[] buffer = new byte[request.ContentLength64];
            request.InputStream.ReadExactly(buffer, 0, buffer.Length);
            string json = Encoding.UTF8.GetString(buffer);
            return JsonSerializer.Deserialize<T>(json);
        }

        private void EsperarTurno(HttpListenerRequest request, HttpListenerResponse response)
        {
            var id = request.QueryString["id"];
            var versionTexto = request.QueryString["version"];
            int.TryParse(versionTexto, out int versionCliente);

            if (string.IsNullOrWhiteSpace(id))
            {
                response.StatusCode = 400;
                return;
            }

            var sala = salas.SolicitarSala(id);
            if(sala == null)
            {
                response.StatusCode = 404;
                return;
            }

            while(activo && !sala.Juego.Terminado && sala.Juego.Version <= versionCliente)
            {
                Thread.Sleep(500);
            }

            RegresarTablero(response, sala, id);
        }


        private string NombreJugador(Sala sala, string jugador)
        {
            if (jugador == "J1") return sala.Jugador1 ?? "Jugador 1";
            if (jugador == "J2") return sala.Jugador2 ?? "Jugador 2";
            return "";
        }

        private void ServirArchivo(HttpListenerResponse response, string nombreArchivo, string contentType)
        {
            string ruta = Path.Combine("Assets", nombreArchivo);

            if (File.Exists(ruta))
            {
                byte[] buffer = File.ReadAllBytes(ruta);
                response.ContentLength64 = buffer.Length;
                response.ContentType = contentType;
                response.OutputStream.Write(buffer, 0, buffer.Length);
                response.StatusCode = 200;
            }
            else
            {
                response.StatusCode = 404;
            }
        }

        public void Detener()
        {
            activo = false;
            mesaService.DetenerTodos();
            servidor.Stop();
            OnLog?.Invoke("Servidor detenido");
        }
    }
}
