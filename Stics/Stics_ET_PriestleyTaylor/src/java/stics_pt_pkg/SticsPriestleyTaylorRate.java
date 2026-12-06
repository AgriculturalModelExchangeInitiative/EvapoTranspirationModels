import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPriestleyTaylorRate
{
    private double referenceEvapotranspiration;
    
    public SticsPriestleyTaylorRate() { }
    
    public SticsPriestleyTaylorRate(SticsPriestleyTaylorRate toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.referenceEvapotranspiration = toCopy.getreferenceEvapotranspiration();
        }
    }
    public double getreferenceEvapotranspiration()
    { return referenceEvapotranspiration; }

    public void setreferenceEvapotranspiration(double _referenceEvapotranspiration)
    { this.referenceEvapotranspiration= _referenceEvapotranspiration; } 
    
}