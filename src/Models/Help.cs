using System.ComponentModel.DataAnnotations;
using Azure.Search.Documents.Indexes;
public class Help
{
    //[SearchableField]
    //[SimpleField(IsKey = true)]
    [Key]
    public string id { get; set; }
    
    [SearchableField]
    public string Category { get; set; }
    
    [SearchableField]
    public string Topic { get; set; }
    
    [SearchableField]
    public string Content { get; set; }
    
    [SearchableField]
    public string Url {get; set;}
}


