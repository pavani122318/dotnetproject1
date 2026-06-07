namespace DOTNETPROJECT.Models;
public class Theater: BaseEntity
{
    public string Name{get;set;}=" ";
    public string Location{get;set;}=" ";
   // public int duration{get;set;}=0;
    //constructor
    public Theater(int id,string Name,string Location)
    {
        Id = id;
        this.Name =Name;
        this.Location =Location;
        



    }

    
}