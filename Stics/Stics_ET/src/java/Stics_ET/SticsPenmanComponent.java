public class SticsPenmanComponent
{
    
    public SticsPenmanComponent() { }

    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double getlatentHeat()
    { return _PsychrometricConstantFromLatentHeat.getlatentHeat(); }
    public void setlatentHeat(double _latentHeat){
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    _PenmanPotentialET.setlatentHeat(_latentHeat);
    }

    public double getlatitude()
    { return _ExtraterrestrialRadiation.getlatitude(); }
    public void setlatitude(double _latitude){
    _ExtraterrestrialRadiation.setlatitude(_latitude);
    }

    public double getangstromA()
    { return _InsolationFraction.getangstromA(); }
    public void setangstromA(double _angstromA){
    _InsolationFraction.setangstromA(_angstromA);
    }

    public double getangstromB()
    { return _InsolationFraction.getangstromB(); }
    public void setangstromB(double _angstromB){
    _InsolationFraction.setangstromB(_angstromB);
    }

    public double getalbedo()
    { return _NetRadiation.getalbedo(); }
    public void setalbedo(double _albedo){
    _NetRadiation.setalbedo(_albedo);
    }
    public void  Calculate_Model(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
        _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
        _SaturationVapourPressureDeficit.Calculate_Model(s, s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
        _ExtraterrestrialRadiation.Calculate_Model(s, s1, r, a, ex);
        _InsolationFraction.Calculate_Model(s, s1, r, a, ex);
        _NetRadiation.Calculate_Model(s, s1, r, a, ex);
        _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double latentHeat;
    private double latitude;
    private double angstromA;
    private double angstromB;
    private double albedo;
    public SticsPenmanComponent(SticsPenmanComponent toCopy) // copy constructor 
    {
        this.latentHeat = toCopy.getlatentHeat();
        this.latitude = toCopy.getlatitude();
        this.angstromA = toCopy.getangstromA();
        this.angstromB = toCopy.getangstromB();
        this.albedo = toCopy.getalbedo();

    }
}