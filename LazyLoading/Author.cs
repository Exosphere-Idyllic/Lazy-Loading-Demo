using System.Collections.Generic; 


public class Author 

{ 

public int Id { get; set; } 

public string? Name { get; set; }  // Agregado ? para nullable 

public virtual ICollection<Book>? Books { get; set; }  // Agregado ? para nullable 

} 