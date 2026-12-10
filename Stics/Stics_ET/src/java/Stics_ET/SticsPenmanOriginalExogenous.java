import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanOriginalExogenous
{
    private double meanTemperature;
    private double vapourPressure;
    private Integer dayOfYear;
    private double globalRadiation;
    private double windSpeed;
    
    public SticsPenmanOriginalExogenous() { }
    
    public SticsPenmanOriginalExogenous(SticsPenmanOriginalExogenous toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.meanTemperature = toCopy.getmeanTemperature();
            this.vapourPressure = toCopy.getvapourPressure();
            this.dayOfYear = toCopy.getdayOfYear();
            this.globalRadiation = toCopy.getglobalRadiation();
            this.windSpeed = toCopy.getwindSpeed();
        }
    }
    public double getmeanTemperature()
    { return meanTemperature; }

    public void setmeanTemperature(double _meanTemperature)
    { this.meanTemperature= _meanTemperature; } 
    
    public double getvapourPressure()
    { return vapourPressure; }

    public void setvapourPressure(double _vapourPressure)
    { this.vapourPressure= _vapourPressure; } 
    
    public Integer getdayOfYear()
    { return dayOfYear; }

    public void setdayOfYear(Integer _dayOfYear)
    { this.dayOfYear= _dayOfYear; } 
    
    public double getglobalRadiation()
    { return globalRadiation; }

    public void setglobalRadiation(double _globalRadiation)
    { this.globalRadiation= _globalRadiation; } 
    
    public double getwindSpeed()
    { return windSpeed; }

    public void setwindSpeed(double _windSpeed)
    { this.windSpeed= _windSpeed; } 
    
}