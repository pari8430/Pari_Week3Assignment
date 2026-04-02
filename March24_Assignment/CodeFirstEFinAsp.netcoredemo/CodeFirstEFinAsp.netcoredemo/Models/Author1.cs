namespace CodeFirstEFinAsp.netcoredemo.Models
{
    public class Author1
    {
        public int ID {  set; get; }
        public string Name { set; get; }
        public IList<Course1> Courses { set; get; }
       
    }
}
