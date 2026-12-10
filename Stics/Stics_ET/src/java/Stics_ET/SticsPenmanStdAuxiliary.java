import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPenmanStdAuxiliary
{
    private double netRadiation;
    private double slopeVapourPressure;
    private double saturationDeficit;
    private double psychrometricConstant;
    
    public SticsPenmanStdAuxiliary() { }
    
    public SticsPenmanStdAuxiliary(SticsPenmanStdAuxiliary toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.netRadiation = toCopy.getnetRadiation();
            this.slopeVapourPressure = toCopy.getslopeVapourPressure();
            this.saturationDeficit = toCopy.getsaturationDeficit();
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
        }
    }
    public double getnetRadiation()
    { return netRadiation; }

    public void setnetRadiation(double _netRadiation)
    { this.netRadiation= _netRadiation; } 
    
    public double getslopeVapourPressure()
    { return slopeVapourPressure; }

    public void setslopeVapourPressure(double _slopeVapourPressure)
    { this.slopeVapourPressure= _slopeVapourPressure; } 
    
    public double getsaturationDeficit()
    { return saturationDeficit; }

    public void setsaturationDeficit(double _saturationDeficit)
    { this.saturationDeficit= _saturationDeficit; } 
    
    public double getpsychrometricConstant()
    { return psychrometricConstant; }

    public void setpsychrometricConstant(double _psychrometricConstant)
    { this.psychrometricConstant= _psychrometricConstant; } 
    
}