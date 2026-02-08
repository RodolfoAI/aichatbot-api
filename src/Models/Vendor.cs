using System.ComponentModel.DataAnnotations;
using Azure.Search.Documents.Indexes;
public class Vendor
{
    //[SearchableField]
    //[SimpleField(IsKey = true)]
    [Key]
    public string Vendor_Code { get; set; }
    
    [SearchableField]
    public string Vendor_Name { get; set; }
    
    [SearchableField]
    public string Alpha_Sort { get; set; }
    
    [SearchableField]
    public string Address_1 { get; set; }
    
    [SearchableField]
    public string Address_2 {get; set;}

    [SearchableField]
    public string Address_3 {get; set;}

    [SearchableField]
    public string State {get; set;}

    [SearchableField]
    public string Zip_Code {get; set;}

    [SearchableField]
    public string Phone {get; set;}

    [SearchableField]
    public string Contact_Name {get; set;}

    [SearchableField]
    public string Terms_Code {get; set;}

    [SearchableField]
    public string Terms_Days {get; set;}

    [SearchableField]
    public string Default_GL_Account {get; set;}

    [SearchableField]
    public string Balance {get; set;}

}
