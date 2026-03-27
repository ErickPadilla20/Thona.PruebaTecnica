using System.Collections.Generic;
using System.Xml.Serialization;

[XmlRoot("DATA")]
public class CatalogoCpResponse
{
    [XmlElement("DESCESTADO")]
    public string Estado { get; set; }

    [XmlElement("CODESTADO")]
    public string CodigoEstado { get; set; }

    [XmlElement("CODMUNICIPIO")]
    public string CodigoMunicipio { get; set; }

    [XmlElement("DESCMUNICIPIO")]
    public string Municipio { get; set; }

    [XmlArray("COLONIAS")]
    [XmlArrayItem("COLONIA")]
    public List<Colonia> Colonias { get; set; } = new List<Colonia>();
}

public class Colonia
{
    [XmlAttribute("ID")]
    public string Id { get; set; }

    [XmlElement("DESCRIPCION_COLONIA")]
    public string Nombre { get; set; }

    [XmlElement("CODIGO_COLONIA")]
    public string Codigo { get; set; }
}