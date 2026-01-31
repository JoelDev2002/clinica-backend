using ClinicaAPI.Models;

namespace ClinicaAPI.Data.Impl
{
    public class CitaBd : ICitaBd
    {
        private List<Cita> citas = new List<Cita>();


        public Cita CreateCita(Cita cita)
        {
            if (cita.CitaId == 0)
            {
                cita.CitaId = citas.Count + 1;

            }

            citas.Add(cita);
            return cita;
        }

        public void DeleteCita(long id)
        {
            var index = citas.FindIndex(c => c.CitaId == id);
            if (index == -1)
            {
                throw new Exception("Cita no encontrado");
            }
            citas.RemoveAt(index);
        }

        public Cita GetCitaById(long id)
        {
            var index =citas.FindIndex(c=>c.CitaId == id);
            if (index == -1)
            {
                throw new Exception("Cita no encontrado");
            }
            return citas[index];
        }

        public List<Cita> GetCitas()
        {
            return citas;
        }

        public Cita UpdateCita(long id, Cita cita)
        {
            var index =citas.FindIndex(c=>c.CitaId == id);
            if (index == -1)
            {
                throw new Exception("Cita no encontrado");
            }
            citas[index] = cita;
            return cita;
        }
    }
}
