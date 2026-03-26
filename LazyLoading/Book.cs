public class Book 

{ 

public int Id { get; set; } 

public string? Title { get; set; }  // Agregado ? para nullable 

public int AuthorId { get; set; } 

public virtual Author? Author { get; set; }  // Agregado ? para nullable 

} 