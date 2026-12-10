public class SticsPenmanOriginalComponent
{
    
    /// <summary>
    /// Constructor of the SticsPenmanOriginalComponent component")
    /// </summary>  
    public SticsPenmanOriginalComponent() { }
    

    //Declaration of the associated strategies
    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    LatentHeatOfVaporization _LatentHeatOfVaporization = new LatentHeatOfVaporization();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double atmosphericPressure
    {
        get
        {
             return _PsychrometricConstant.atmosphericPressure; 
        }
        set
        {
            _PsychrometricConstant.atmosphericPressure = value;
        }
    }
    public bool prescribeLatentHeat
    {
        get
        {
             return _LatentHeatOfVaporization.prescribeLatentHeat; 
        }
        set
        {
            _LatentHeatOfVaporization.prescribeLatentHeat = value;
        }
    }
    public double latentHeatPrescribed
    {
        get
        {
             return _LatentHeatOfVaporization.latentHeatPrescribed; 
        }
        set
        {
            _LatentHeatOfVaporization.latentHeatPrescribed = value;
        }
    }
    public double latitude
    {
        get
        {
             return _ExtraterrestrialRadiation.latitude; 
        }
        set
        {
            _ExtraterrestrialRadiation.latitude = value;
        }
    }
    public double angstromA
    {
        get
        {
             return _InsolationFraction.angstromA; 
        }
        set
        {
            _InsolationFraction.angstromA = value;
        }
    }
    public double angstromB
    {
        get
        {
             return _InsolationFraction.angstromB; 
        }
        set
        {
            _InsolationFraction.angstromB = value;
        }
    }
    public double albedo
    {
        get
        {
             return _NetRadiation.albedo; 
        }
        set
        {
            _NetRadiation.albedo = value;
        }
    }

    public void  CalculateModel(SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex)
    {
        _PsychrometricConstant.CalculateModel(s,s1, r, a, ex);
        _LatentHeatOfVaporization.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _SaturationVapourPressureDeficit.CalculateModel(s,s1, r, a, ex);
        _ExtraterrestrialRadiation.CalculateModel(s,s1, r, a, ex);
        _InsolationFraction.CalculateModel(s,s1, r, a, ex);
        _NetRadiation.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPenmanOriginalComponent(SticsPenmanOriginalComponent toCopy): this() // copy constructor 
    {

        atmosphericPressure = toCopy.atmosphericPressure;
        prescribeLatentHeat = toCopy.prescribeLatentHeat;
        latentHeatPrescribed = toCopy.latentHeatPrescribed;
        latitude = toCopy.latitude;
        angstromA = toCopy.angstromA;
        angstromB = toCopy.angstromB;
        albedo = toCopy.albedo;
    }
    /// <summary>
    /// Initialization of SticsPenmanOriginal component
    /// </summary>
    public void Init(SticsPenmanOriginalState s, SticsPenmanOriginalState s1, SticsPenmanOriginalRate r, SticsPenmanOriginalAuxiliary a, SticsPenmanOriginalExogenous ex)
    {
    }

}