using System;

namespace FlightLib
{
    // un cambio de velocidad de un vuelo, para guardarlo en el historial
    public class CambioVelocidad
    {
        string idVuelo;
        string compania;
        double velocidadAnterior;
        double velocidadNueva;
        DateTime fechaHora; // cuando se hizo el cambio

        // crea el cambio con los datos del vuelo y la hora de ahora
        public CambioVelocidad(string idVuelo, string compania, double velocidadAnterior, double velocidadNueva)
        {
            this.idVuelo = idVuelo;
            this.compania = compania;
            this.velocidadAnterior = velocidadAnterior;
            this.velocidadNueva = velocidadNueva;
            this.fechaHora = DateTime.Now;
        }

        // gets de cada dato
        public string GetIdVuelo()
        {
            return idVuelo;
        }

        public string GetCompania()
        {
            return compania;
        }

        public double GetVelocidadAnterior()
        {
            return velocidadAnterior;
        }

        public double GetVelocidadNueva()
        {
            return velocidadNueva;
        }

        public DateTime GetFechaHora()
        {
            return fechaHora;
        }
    }
}