public class SticsPriestleyTaylorComponent
{
    
    /// <summary>
    /// Constructor of the SticsPriestleyTaylorComponent component")
    /// </summary>  
    public SticsPriestleyTaylorComponent() { }
    

    //Declaration of the associated strategies
    PsychrometricConstant _PsychrometricConstant = new PsychrometricConstant();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorReferenceET _PriestleyTaylorReferenceET = new PriestleyTaylorReferenceET();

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
    public double albedo
    {
        get
        {
             return _NetRadiationEquilibrium.albedo; 
        }
        set
        {
            _NetRadiationEquilibrium.albedo = value;
        }
    }
    public double latentHeat
    {
        get
        {
             return _NetRadiationEquilibrium.latentHeat; 
        }
        set
        {
            _NetRadiationEquilibrium.latentHeat = value;
        }
    }
    public double transmissionCoefficient
    {
        get
        {
             return _NetRadiationEquilibrium.transmissionCoefficient; 
        }
        set
        {
            _NetRadiationEquilibrium.transmissionCoefficient = value;
        }
    }
    public double netLongwaveConstant
    {
        get
        {
             return _NetRadiationEquilibrium.netLongwaveConstant; 
        }
        set
        {
            _NetRadiationEquilibrium.netLongwaveConstant = value;
        }
    }
    public double alphaPT
    {
        get
        {
             return _PriestleyTaylorReferenceET.alphaPT; 
        }
        set
        {
            _PriestleyTaylorReferenceET.alphaPT = value;
        }
    }

    public void  CalculateModel(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
        _PsychrometricConstant.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiationEquilibrium.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorReferenceET.CalculateModel(s,s1, r, a, ex);
    }
    
    public SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent toCopy): this() // copy constructor 
    {

        atmosphericPressure = toCopy.atmosphericPressure;
        albedo = toCopy.albedo;
        latentHeat = toCopy.latentHeat;
        transmissionCoefficient = toCopy.transmissionCoefficient;
        netLongwaveConstant = toCopy.netLongwaveConstant;
        alphaPT = toCopy.alphaPT;
    }
    /// <summary>
    /// Initialization of SticsPriestleyTaylor component
    /// </summary>
    public void Init(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
    }

}