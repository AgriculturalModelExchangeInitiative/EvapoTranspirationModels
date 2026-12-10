import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPriestleyTaylorOriginalExogenous
{
    private double meanTemperature;
    private double globalRadiation;
    
    public SticsPriestleyTaylorOriginalExogenous() { }
    
    public SticsPriestleyTaylorOriginalExogenous(SticsPriestleyTaylorOriginalExogenous toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.meanTemperature = toCopy.getmeanTemperature();
            this.globalRadiation = toCopy.getglobalRadiation();
        }
    }
    public double getmeanTemperature()
    { return meanTemperature; }

    public void setmeanTemperature(double _meanTemperature)
    { this.meanTemperature= _meanTemperature; } 
    
    public double getglobalRadiation()
    { return globalRadiation; }

    public void setglobalRadiation(double _globalRadiation)
    { this.globalRadiation= _globalRadiation; } 
    
}