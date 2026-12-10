import  java.io.*;
import  java.util.*;
import java.time.LocalDateTime;

public class SticsPriestleyTaylorOriginalAuxiliary
{
    private double psychrometricConstant;
    private double slopeVapourPressure;
    private double netRadiationEquivalentEvaporation;
    private double equilibriumEvaporation;
    
    public SticsPriestleyTaylorOriginalAuxiliary() { }
    
    public SticsPriestleyTaylorOriginalAuxiliary(SticsPriestleyTaylorOriginalAuxiliary toCopy, boolean copyAll) // copy constructor 
    {
        if (copyAll)
        {
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
            this.slopeVapourPressure = toCopy.getslopeVapourPressure();
            this.netRadiationEquivalentEvaporation = toCopy.getnetRadiationEquivalentEvaporation();
            this.equilibriumEvaporation = toCopy.getequilibriumEvaporation();
            this.psychrometricConstant = toCopy.getpsychrometricConstant();
            this.slopeVapourPressure = toCopy.getslopeVapourPressure();
            this.netRadiationEquivalentEvaporation = toCopy.getnetRadiationEquivalentEvaporation();
            this.equilibriumEvaporation = toCopy.getequilibriumEvaporation();
        }
    }
    public double getpsychrometricConstant()
    { return psychrometricConstant; }

    public void setpsychrometricConstant(double _psychrometricConstant)
    { this.psychrometricConstant= _psychrometricConstant; } 
    
    public double getslopeVapourPressure()
    { return slopeVapourPressure; }

    public void setslopeVapourPressure(double _slopeVapourPressure)
    { this.slopeVapourPressure= _slopeVapourPressure; } 
    
    public double getnetRadiationEquivalentEvaporation()
    { return netRadiationEquivalentEvaporation; }

    public void setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation)
    { this.netRadiationEquivalentEvaporation= _netRadiationEquivalentEvaporation; } 
    
    public double getequilibriumEvaporation()
    { return equilibriumEvaporation; }

    public void setequilibriumEvaporation(double _equilibriumEvaporation)
    { this.equilibriumEvaporation= _equilibriumEvaporation; } 
    
}