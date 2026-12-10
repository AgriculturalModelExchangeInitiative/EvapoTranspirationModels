import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanRate
{
    private double potentialEvapotranspiration;
    
    public SticsPenmanRate() { }
    
    public SticsPenmanRate(SticsPenmanRate toCopy, boolean copyAll) // copy constructor 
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