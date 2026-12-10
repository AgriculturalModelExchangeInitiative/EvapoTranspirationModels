public class SticsPenmanComponent
{
    
    /// <summary>
    /// Constructor of the SticsPenmanComponent component")
    /// </summary>  
    public SticsPenmanComponent() { }
    

    //Declaration of the associated strategies
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    SaturationVapourPressureDeficit _SaturationVapourPressureDeficit = new SaturationVapourPressureDeficit();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    ExtraterrestrialRadiation _ExtraterrestrialRadiation = new ExtraterrestrialRadiation();
    InsolationFraction _InsolationFraction = new InsolationFraction();
    NetRadiation _NetRadiation = new NetRadiation();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

    public double latentHeat
    {
        get
        {
             return _PsychrometricConstantFromLatentHeat.latentHeat; 
        }
        set
        {
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
            _PenmanPotentialET.latentHeat = value;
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

    public void  CalculateModel(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _SaturationVapourPressureDeficit.CalculateModel(s,s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _ExtraterrestrialRadiation.CalculateModel(s,s1, r, a, ex);
        _InsolationFraction.CalculateModel(s,s1, r, a, ex);
        _NetRadiation.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPenmanComponent(SticsPenmanComponent toCopy): this() // copy constructor 
    {

        latentHeat = toCopy.latentHeat;
        latitude = toCopy.latitude;
        angstromA = toCopy.angstromA;
        angstromB = toCopy.angstromB;
        albedo = toCopy.albedo;
    }
    /// <summary>
    /// Initialization of SticsPenman component
    /// </summary>
    public void Init(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
    {
    }

}