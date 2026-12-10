import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanOriginalAuxiliary
{
    private double psychrometricConstant;
    private double latentHeat;
    private double slopeVapourPressure;
    private double saturationDeficit;
    private double saturationVapourPressure;
    private double extraterrestrialRadiation;
    private double solarDeclination;
    private double insolationFraction;
    private double netLongwaveRadiation;
    private double netRadiation;
    
    public SticsPenmanOriginalAuxiliary() { }
    
    public SticsPenmanOriginalAuxiliary(SticsPenmanOriginalAuxiliary toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
            this.latentHeat = toCopy.getlatentHeat();
            this.slopeVapourPressure = toCopy.getslopeVapourPressure();
            this.saturationDeficit = toCopy.getsaturationDeficit();
            this.saturationVapourPressure = toCopy.getsaturationVapourPressure();
            this.extraterrestrialRadiation = toCopy.getextraterrestrialRadiation();
            this.solarDeclination = toCopy.getsolarDeclination();
            this.insolationFraction = toCopy.getinsolationFraction();
            this.netLongwaveRadiation = toCopy.getnetLongwaveRadiation();
            this.netRadiation = toCopy.getnetRadiation();
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
            this.latentHeat = toCopy.getlatentHeat();
            this.slopeVapourPressure = toCopy.getslopeVapourPressure();
            this.saturationDeficit = toCopy.getsaturationDeficit();
            this.extraterrestrialRadiation = toCopy.getextraterrestrialRadiation();
            this.insolationFraction = toCopy.getinsolationFraction();
            this.netRadiation = toCopy.getnetRadiation();
        }
    }
    public double getpsychrometricConstant()
    { return psychrometricConstant; }

    public void setpsychrometricConstant(double _psychrometricConstant)
    { this.psychrometricConstant= _psychrometricConstant; } 
    
    public double getlatentHeat()
    { return latentHeat; }

    public void setlatentHeat(double _latentHeat)
    { this.latentHeat= _latentHeat; } 
    
    public double getslopeVapourPressure()
    { return slopeVapourPressure; }

    public void setslopeVapourPressure(double _slopeVapourPressure)
    { this.slopeVapourPressure= _slopeVapourPressure; } 
    
    public double getsaturationDeficit()
    { return saturationDeficit; }

    public void setsaturationDeficit(double _saturationDeficit)
    { this.saturationDeficit= _saturationDeficit; } 
    
    public double getsaturationVapourPressure()
    { return saturationVapourPressure; }

    public void setsaturationVapourPressure(double _saturationVapourPressure)
    { this.saturationVapourPressure= _saturationVapourPressure; } 
    
    public double getextraterrestrialRadiation()
    { return extraterrestrialRadiation; }

    public void setextraterrestrialRadiation(double _extraterrestrialRadiation)
    { this.extraterrestrialRadiation= _extraterrestrialRadiation; } 
    
    public double getsolarDeclination()
    { return solarDeclination; }

    public void setsolarDeclination(double _solarDeclination)
    { this.solarDeclination= _solarDeclination; } 
    
    public double getinsolationFraction()
    { return insolationFraction; }

    public void setinsolationFraction(double _insolationFraction)
    { this.insolationFraction= _insolationFraction; } 
    
    public double getnetLongwaveRadiation()
    { return netLongwaveRadiation; }

    public void setnetLongwaveRadiation(double _netLongwaveRadiation)
    { this.netLongwaveRadiation= _netLongwaveRadiation; } 
    
    public double getnetRadiation()
    { return netRadiation; }

    public void setnetRadiation(double _netRadiation)
    { this.netRadiation= _netRadiation; } 
    
}