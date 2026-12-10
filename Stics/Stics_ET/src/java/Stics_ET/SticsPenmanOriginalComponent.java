public class SticsPenmanOriginalComponent
{
    
    public SticsPenmanOriginalComponent() { }

    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    LatentHeatOfVaporization _LatentHeatOfVaporization = new LatentHeatOfVaporization();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double getatmosphericPressure()
    { return _PsychrometricConstant.getatmosphericPressure(); }
    public void setatmosphericPressure(double _atmosphericPressure){
    _PsychrometricConstant.setatmosphericPressure(_atmosphericPressure);
    }

    public Boolean getprescribeLatentHeat()
    { return _LatentHeatOfVaporization.getprescribeLatentHeat(); }
    public void setprescribeLatentHeat(Boolean _prescribeLatentHeat){
    _LatentHeatOfVaporization.setprescribeLatentHeat(_prescribeLatentHeat);
    }

    public double getlatentHeatPrescribed()
    { return _LatentHeatOfVaporization.getlatentHeatPrescribed(); }
    public void setlatentHeatPrescribed(double _latentHeatPrescribed){
    _LatentHeatOfVaporization.setlatentHeatPrescribed(_latentHeatPrescribed);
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
    public void  Calculate_Model(SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex)
    {
        _PsychrometricConstant.Calculate_Model(s, s1, r, a, ex);
        _LatentHeatOfVaporization.Calculate_Model(s, s1, r, a, ex);
        _SlopeSaturationVapourPressure.Calculate_Model(s, s1, r, a, ex);
        _SaturationVapourPressureDeficit.Calculate_Model(s, s1, r, a, ex);
        _ExtraterrestrialRadiation.Calculate_Model(s, s1, r, a, ex);
        _InsolationFraction.Calculate_Model(s, s1, r, a, ex);
        _NetRadiation.Calculate_Model(s, s1, r, a, ex);
        _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
    }
    private double atmosphericPressure;
    private Boolean prescribeLatentHeat;
    private double latentHeatPrescribed;
    private double latitude;
    private double angstromA;
    private double angstromB;
    private double albedo;
    public SticsPenmanOriginalComponent(SticsPenmanOriginalComponent toCopy) // copy constructor 
    {
        this.atmosphericPressure = toCopy.getatmosphericPressure();
        this.prescribeLatentHeat = toCopy.getprescribeLatentHeat();
        this.latentHeatPrescribed = toCopy.getlatentHeatPrescribed();
        this.latitude = toCopy.getlatitude();
        this.angstromA = toCopy.getangstromA();
        this.angstromB = toCopy.getangstromB();
        this.albedo = toCopy.getalbedo();

    }
}