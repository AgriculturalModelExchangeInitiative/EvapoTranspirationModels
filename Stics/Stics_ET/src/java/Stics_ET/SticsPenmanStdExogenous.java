import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanStdExogenous
{
    private double windSpeed;
    
    public SticsPenmanStdExogenous() { }
    
    public SticsPenmanStdExogenous(SticsPenmanStdExogenous toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.windSpeed = toCopy.getwindSpeed();
        }
    }
    public double getwindSpeed()
    { return windSpeed; }

    public void setwindSpeed(double _windSpeed)
    { this.windSpeed= _windSpeed; } 
    
}