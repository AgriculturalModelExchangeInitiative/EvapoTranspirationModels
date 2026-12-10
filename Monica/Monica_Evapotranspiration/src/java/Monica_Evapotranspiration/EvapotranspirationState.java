import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;
public class EvapotranspirationState
{
    private double surface_water_storage;
    private Double [] soil_moisture;
    
    public EvapotranspirationState() { }
    
    public EvapotranspirationState(EvapotranspirationState toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.surface_water_storage = toCopy.getsurface_water_storage();
            soil_moisture = new Double[toCopy.getsoil_moisture().length];
        for (int i = 0; i < toCopy.getsoil_moisture().length; i++)
        {
            soil_moisture[i] = toCopy.getsoil_moisture()[i];
        }
        }
    }
    public double getsurface_water_storage()
    { return surface_water_storage; }

    public void setsurface_water_storage(double _surface_water_storage)
    { this.surface_water_storage= _surface_water_storage; } 
    
    public Double [] getsoil_moisture()
    { return soil_moisture; }

    public void setsoil_moisture(Double [] _soil_moisture)
    { this.soil_moisture= _soil_moisture; } 
    
}