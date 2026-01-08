namespace PRoiect_poo;

public class Hotel
{
    public TimeOnly ora_start_checkin { get; private set; }
    public TimeOnly ora_stop_checkin { get; private set; }
    public TimeOnly ora_checkout { get; private set; }
    public List<Camera> lista_camere { get; private set; }
    private int cnt = 0;
    private int cnt_rezervari = 0;
    public List<Rezervari> lista_rezarvari { get; private set; }

    public Hotel()
    {
        lista_camere = new List<Camera>();
        lista_rezarvari = new List<Rezervari>();
        ora_start_checkin=new TimeOnly(12,00);
        ora_stop_checkin=new TimeOnly(20,00);
        ora_checkout=new TimeOnly(12,00);
    }

    public void Adaugare_camera(Camera.Tip_Camera tip, List<Camera.Facilitati> facilitati)
    {
        Camera camera_noua = new Camera(cnt++, tip, facilitati);
        lista_camere.Add(camera_noua);
    }

    public void Stergere_camera(int Nrcameraid) //intu e nr camerei
    {
        foreach (var cam in lista_camere)
        {
            if (cam.Nr_camera == Nrcameraid)
                lista_camere.Remove(cam);
        }
    }

    public Camera GetCamera(int NrCameraid) //ptc cand modifica adminu o camera
    {
        foreach (var cam in lista_camere)
        {
            if (cam.Nr_camera == NrCameraid)
                return cam;
        }

        throw new Exception("Camera negasita");
    }
    
//aici is toate rez+alea istorice
    public void Adaugare_rezervari(Rezervari rezervare)
    {
        lista_rezarvari.Add(rezervare);
    }

    public void Vizualizare_Rezervari()
    {
        Vizualizare_Rezervari_List(lista_rezarvari);
    }
//aici e lista cu rez active
    public void Vizualizare_Rezervari_Active()
    {
        List<Rezervari> rezervari_active = new List<Rezervari>();
        foreach (var rezervare in lista_rezarvari)
        {
            if (rezervare.activa)
            {
                rezervari_active.Add(rezervare);
            }
        }
        
        Vizualizare_Rezervari_List(rezervari_active);
    }

    //aici se vad rezervarile in general primeste lista de rezervari si o afiseaza
    void Vizualizare_Rezervari_List(List<Rezervari> rezervari)
    {
        int counter = 0;
        foreach (var rezervare in rezervari)
        {
            Console.WriteLine("Rezervare " + counter++ + "; "
                              + "Nr Camera: " + rezervare.Camera.Nr_camera
                              + "Client: " + rezervare.Nume_client);
        }
    }

    //metoda care poate schmba mereu cva sa nu mai modific mereu contructoru
    public void setare_ore(TimeOnly in_cek, TimeOnly out_cek, TimeOnly cekout)
    {
        ora_start_checkin = in_cek;
        ora_stop_checkin = out_cek;
        ora_checkout = cekout;
    }

    public List<Camera> cauta_camere(DateOnly start_perioada, DateOnly sfarsit_perioada, Camera.Tip_Camera tip, List<Camera.Facilitati> facilitatili)
    {
        List<Camera> camere_gasite = new List<Camera>();
        foreach(Camera camera in lista_camere)
        {
            if (!camera.Tip.Equals(tip))//tipu e unu singur facilitati sunt mai multe
            {
                continue;
            }

            bool facilitati_indeplinite = true;//e un checker
            foreach (Camera.Facilitati facilitate in facilitatili)
            {
                if (!camera.Facilitati_cam.Contains(facilitate))
                {
                    facilitati_indeplinite = false;//cheker=false => iesi din bucla si nu o adaugi
                    break;
                }
            }

            if (!facilitati_indeplinite)
            {
                continue;
            }

            if (intercalare_rezervari(camera, start_perioada, sfarsit_perioada))
            {
                continue;
            }
            
            camere_gasite.Add(camera);//doar pe alea neintercalate
        }

        return camere_gasite;
    }

    private bool intercalare_rezervari(Camera camera, DateOnly start_perioada, DateOnly sfarsit_perioada)
    {
        foreach (Rezervari rezervare in lista_rezarvari)//lista din hotel
        {
            if (rezervare.Camera == camera)//daca rezervarea==camera curenta(==se asigura ce e acelasi obirct(ps sa ma fut in ei pointeri))
            {
                if (rezervare.Inceput_rezervare.CompareTo(sfarsit_perioada) > 0 //sf trb mai mare decat inceputu
                    || rezervare.Sfarsit_rezervare.CompareTo(start_perioada) > 0)//daca e una true => se intercaleaza rezervarile
                {
                    return true;
                }
            }
        }
        
        return false;
    }

    private Camera camera_dupa_id(int id)
    {
        foreach (Camera camera in lista_camere)
        {
            if (camera.Nr_camera == id)
            {
                return camera;
            }
        }

        return null;
    }
    
    public void rezervare_camera(string nume, DateOnly start_rez ,DateOnly stop_rez,int nr_cam)
    {
        Camera cam_rez = camera_dupa_id(nr_cam);//am salavat camera dupa id
        if (intercalare_rezervari(cam_rez, start_rez, stop_rez) == true)
        {
            Console.WriteLine("Rezervarea nu s a putut face deoarece camera selectata este indisponibila");
            return;
        }

        Rezervari rezervare = new Rezervari(nume, cam_rez, start_rez, stop_rez, cnt_rezervari++);
        lista_rezarvari.Add(rezervare);   
    }
    
    public void afisare_rezervari(string nume)
    {
        Console.WriteLine("Lista Rezervari:");
        foreach (Rezervari rez in lista_rezarvari)
        {
            if (rez.Nume_client.Equals(nume))
            {
                Console.WriteLine(
                    $"Id camera: {rez.Camera} ,Data incepere rezervare {rez.Inceput_rezervare.ToString()},Data sfarsire Rezervare{rez.Sfarsit_rezervare.ToString()}");
            }
        }
    }
    
    public void anulare_rezervare(int id)
    {
        foreach (Rezervari rezervare in  lista_rezarvari)
        {
            if (rezervare.id == id)
            {
                lista_rezarvari.Remove(rezervare);
            }
        }
    }
    
    public void modificare_rezervare(Rezervari rezervare, DateOnly new_start_date, DateOnly new_end_date)
    {
        if (intercalare_rezervari(rezervare.Camera, new_start_date, new_end_date)) {
            Console.WriteLine("Rezervarea nu s a putut modifica deoarece camera selectata este indisponibila");
            return;
        }

        rezervare.setare_inceput_rezervare(new_end_date);//modificam data de incepere a rezervari cu data noua
        rezervare.setare_sfarsit_rezervare(new_end_date);
    }
}
    