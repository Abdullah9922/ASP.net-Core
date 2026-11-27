using Prototype_Pattern;

Document document1 = new Document
{
    Title = "Sample Document",
    Content = "This is a sample document.",
    CreatedDate = DateTime.Now,
    ModifiedDate = DateTime.Now,
    Author = "John Doe",
    Size = 1024
};


Document document2 = document1.Copy();

Console.WriteLine(document1.Title);
Console.WriteLine(document2.Title);
