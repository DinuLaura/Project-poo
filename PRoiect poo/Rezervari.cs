using System.Data.Common;
using System.Diagnostics.Contracts;

namespace PRoiect_poo;

public class Rezervari
{
    public int id { get; private set; }
    public string Nume_client { get; private set; }
    public Camera Camera { get; set; }
    
    public DateOnly Inceput_rezervare{ get; private set; }
    public DateOnly Sfarsit_rezervare { get; private set; }
    public bool activa { get; private set; }
    
    public enum Status_rezervare {REZERVARE_FACUTA,REZERVARE_ANULATA}

    public Status_rezervare Status { get; set; }
    
    public Rezervari(string numeClient, Camera camere, DateOnly inceput_rezervare, DateOnly sfarsit_rezervare, int identificator)
    {
        Inceput_rezervare = inceput_rezervare;
        Sfarsit_rezervare = sfarsit_rezervare;
        Nume_client = numeClient;
        Camera = camere;
        id = identificator;
    }
    
    public void Schimb_Status(Status_rezervare Status_nou)
    {
        Status = Status_nou;
    }

    public void setare_inceput_rezervare(DateOnly inceput_rezervare)
    {
        Inceput_rezervare = inceput_rezervare;
    }
    
    public void setare_sfarsit_rezervare(DateOnly sfarsit_rezervare)
    {
        Sfarsit_rezervare = sfarsit_rezervare;
    }
}