namespace PRoiect_poo;
// doar administratorul poate accesa hotelul pentru ca doar
// el primeste obiecul hotel in constructor
public class Administrator : Utilizator
{
    public Hotel Hotel { get; set; }
      
    public Administrator(string nume, string parola, Hotel hotel)
    {
        Nume = nume;
        Parola = parola;
        Hotel = hotel;
    }
    
    void Creare_cam(Camera.Tip_Camera tip, List<Camera.Facilitati> facilitati)//primeste hotelul din constructor
    {
        Hotel.Adaugare_camera(tip, facilitati);
    }

    void Stergere_cam(int NrCamera)
    {
        Hotel.Stergere_camera(NrCamera);
    }

    void Schimba_status_camera(int NrCamera, Camera.Status_camera status)
    {
        Hotel.GetCamera(NrCamera).Schimb_Status(status);
    }

    void Schimba_status_rezervare(Camera camera, String client, Rezervari.Status_rezervare status)
    {
        foreach (var rezervare in Hotel.lista_rezarvari)
        {
            if (rezervare.Camera.Nr_camera == camera.Nr_camera
                && rezervare.Nume_client == client)
            {
                rezervare.Schimb_Status(status);
            }
        }
    }

    void Setare_Intervale_ore(TimeOnly ora_start_checkin, TimeOnly ora_stop_checkin, TimeOnly ora_checkout)
    {
        Hotel.setare_ore(ora_start_checkin,ora_stop_checkin,ora_checkout);
    }
}