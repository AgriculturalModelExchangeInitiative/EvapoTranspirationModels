import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPriestleyTaylorRate
{
    private double potentialEvapotranspiration;
    
    public SticsPriestleyTaylorRate() { }
    
    public SticsPriestleyTaylorRate(SticsPriestleyTaylorRate toCopy, boolean copyAll) // copy constructor 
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