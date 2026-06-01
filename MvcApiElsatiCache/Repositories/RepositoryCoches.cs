using MvcApiElsatiCache.Models;
using System.Xml.Linq;

namespace MvcApiElsatiCache.Repositories
{
    public class RepositoryCoches
    {
        private XDocument document;
        public RepositoryCoches()
        {
            string path = "MvcApiElsatiCache.Documents.coches.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(path);
            this.document = XDocument.Load(stream);
        }
        public List<Coche> GetCoches()
        {
            var consulta = from datos in this.document.Descendants("coche")
                           select new Coche
                           {
                               IdCoche = int.Parse(datos.Element("idcoche").Value),
                               Marca = datos.Element("marca").Value,
                               Modelo = datos.Element("modelo").Value,
                               Imagen = datos.Element("imagen").Value,
                           };
            return consulta.ToList();
        }
        public Coche FindCoche(int id)
        {
            return GetCoches().FirstOrDefault(x => x.IdCoche == id);
        }
    }
}
