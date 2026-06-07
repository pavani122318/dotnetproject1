namespace DOTNETPROJECT.Models;
public class Movie : BaseEntity
{
    public string Title{get;set;}=" ";
    public string Language{get;set;}=" ";
    public int duration{get;set;}=0;
    //constructor
    public Movie(int id,string title,string language,int duration)
    {
        Id = id;
        Title=title;
        Language=language;
        duration = duration;



    }

    
}