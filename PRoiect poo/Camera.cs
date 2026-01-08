namespace PRoiect_poo;

public class Camera
{
    public int Nr_camera { get; private set; }
    public enum Status_camera {LIBERA,OCUPAT,IN_CURATENIE,INDISPONIBILA}
    
    public enum Tip_Camera{CAMERA_SINGLE,CAMERA_DOUBLE,CAMERA_GRUP}
    public enum Facilitati{JACUZZI,BOAREDGAMES,BUCATARIE,MIFFY}
    public Status_camera Status { get; set; }
    public Tip_Camera Tip { get; private set; }
    public List<Facilitati> Facilitati_cam { get; private set; }//o lista de facilatati care POATE contine toate una sau niciuna din facilitati
    
    public TimeOnly Checkin { get; private set; }
    public TimeOnly Checkout { get; private set; }
    
    public Camera(int nrCamera, Tip_Camera tip, List<Facilitati> facilitati_cam)
    {
        Nr_camera = nrCamera;
        Tip = tip;
        Facilitati_cam = facilitati_cam;
    }

    public void Schimb_Status(Status_camera Status_nou)
    {
        Status = Status_nou;
    }

    public void marcheaza_checkin(TimeOnly checkin)
    {
        Checkin = checkin;
    }
    
    public void marcheaza_checkout(TimeOnly checkout)
    {
        Checkout = checkout;
    }
    

}