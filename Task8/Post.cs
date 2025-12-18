
public class Post
{
    public string Title;
    public string Description;
    public int LikeCount;
    public List<string> Comments;
    public bool IsPublished;

    public void Publish()
    {
        System.Console.WriteLine("The post Is published.");
        IsPublished = true;
    }

    public void Like()
    {
        for (int i=1; i<LikeCount; i++)
        {
            i++;
        }
    }

    public void Comment(string message)
    {
        
    }
}