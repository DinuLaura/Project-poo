using System.ComponentModel.Design;

namespace PRoiect_poo;

public class Aplicatie
{
    private List<Utilizator> utilizatori;
    public Hotel Hotel { get; private set; }
    
    void creare_utilizator(string nume, string parola, bool isAdmin)
    {
        Utilizator utilizator;
        
        if (isAdmin)
        {
            utilizator = new Administrator(nume, parola, Hotel);
        }
        else
        {
            utilizator= new Client(nume, parola);
        }
        
        utilizatori.Add(utilizator);
    }

    public Utilizator verificare_utilizator(string nume_util, string parola_util)//argum sunt alea pe care le caut eu
    {
        foreach (Utilizator util in utilizatori)
        {
            if (util.Nume.Equals(nume_util))
            {
                if (util.Parola.Equals(parola_util))
                {
                    return util;
                }
            }
        }
        return null;
    }
}