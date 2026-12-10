import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanOriginalRate
{
    private double potentialEvapotranspiration;
    
    public SticsPenmanOriginalRate() { }
    
    public SticsPenmanOriginalRate(SticsPenmanOriginalRate toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.potentialEvapotranspiration = toCopy.getpotentialEvapotranspiration();
        }
    }
    public double getpotentialEvapotranspiration()
    { return potentialEvapotranspiration; }

    public void setpotentialEvapotranspiration(double _potentialEvapotranspiration)
    { this.potentialEvapotranspiration= _potentialEvapotranspiration; } 
    
}