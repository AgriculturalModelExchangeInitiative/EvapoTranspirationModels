import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPriestleyTaylorStdExogenous
{
    private double netRadiation;
    
    public SticsPriestleyTaylorStdExogenous() { }
    
    public SticsPriestleyTaylorStdExogenous(SticsPriestleyTaylorStdExogenous toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.netRadiation = toCopy.getnetRadiation();
        }
    }
    public double getnetRadiation()
    { return netRadiation; }

    public void setnetRadiation(double _netRadiation)
    { this.netRadiation= _netRadiation; } 
    
}