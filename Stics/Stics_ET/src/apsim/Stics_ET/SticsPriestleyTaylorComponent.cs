using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPriestleyTaylor component
/// </summary>
public class SticsPriestleyTaylorComponent 
{

    /// <summary>
    ///  constructor of SticsPriestleyTaylor component
    /// </summary>
    public SticsPriestleyTaylorComponent() {}

    //Declaration of the associated strategies
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    SlopeSaturationVapourPressure _SlopeSaturationVapourPressure = new SlopeSaturationVapourPressure();
    NetRadiationEquilibrium _NetRadiationEquilibrium = new NetRadiationEquilibrium();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    /// <summary>
    /// Gets and sets the latent heat of vaporisation; one of the three AgMIP ET2 treatment levels
    /// </summary>
    [Description("latent heat of vaporisation; one of the three AgMIP ET2 treatment levels")] 
    [Units("MJ kg-1")] 
    public double latentHeat
    {
        get
        {
             return _PsychrometricConstantFromLatentHeat.latentHeat; 
        }
        set
        {
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
            _NetRadiationEquilibrium.latentHeat = value;
        }
    }

    /// <summary>
    /// Gets and sets the surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    /// </summary>
    [Description("surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23")] 
    [Units("")] 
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

    /// <summary>
    /// Gets and sets the shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("")] 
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

    /// <summary>
    /// Gets and sets the constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("MJ m-2 d-1")] 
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

    /// <summary>
    /// Gets and sets the Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    /// </summary>
    [Description("Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40")] 
    [Units("")] 
    public double alphaPT
    {
        get
        {
             return _PriestleyTaylorPotentialET.alphaPT; 
        }
        set
        {
            _PriestleyTaylorPotentialET.alphaPT = value;
        }
    }

    /// <summary>
    /// Algorithm of SticsPriestleyTaylor component
    /// </summary>
    public void CalculateModel(SticsPriestleyTaylorState s,SticsPriestleyTaylorState s1,SticsPriestleyTaylorRate r,SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylorExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _SlopeSaturationVapourPressure.CalculateModel(s,s1, r, a, ex);
        _NetRadiationEquilibrium.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPriestleyTaylor component
    /// </summary>
    public void Init(SticsPriestleyTaylorState s, SticsPriestleyTaylorState s1, SticsPriestleyTaylorRate r, SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylorExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPriestleyTaylor component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPriestleyTaylorComponent(SticsPriestleyTaylorComponent toCopy): this() // copy constructor 
    {
        latentHeat = toCopy.latentHeat;
        albedo = toCopy.albedo;
        transmissionCoefficient = toCopy.transmissionCoefficient;
        netLongwaveConstant = toCopy.netLongwaveConstant;
        alphaPT = toCopy.alphaPT;
}
}