import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanRate
{
    private double referenceEvapotranspiration;
    
    public SticsPenmanRate() { }
    
    public SticsPenmanRate(SticsPenmanRate toCopy, boolean copyAll) // copy constructor 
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