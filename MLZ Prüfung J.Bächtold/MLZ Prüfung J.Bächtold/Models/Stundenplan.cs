using System;
using System.Collections.Generic;

namespace MLZ_Prüfung_J.Bächtold.Models;

public partial class Stundenplan
{
    public int Id { get; set; }

    public string Klasse { get; set; } = null!;

    public DateOnly Datum { get; set; }

    public TimeOnly Uhrzeit { get; set; }

    public string Lehrer { get; set; } = null!;

    public string Schulzimmer { get; set; } = null!;
}
