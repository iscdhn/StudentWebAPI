using System;
using System.Collections.Generic;

namespace StudentWebAPI.Data;

public partial class Student
{
    public int Roll { get; set; }

    public string? Name { get; set; }

    public string? Gender { get; set; }

    public DateOnly? Dob { get; set; }
}
