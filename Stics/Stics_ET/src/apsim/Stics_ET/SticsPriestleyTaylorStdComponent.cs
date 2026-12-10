using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPriestleyTaylorStd component
/// </summary>
public class SticsPriestleyTaylorStdComponent 
{

    /// <summary>
    ///  constructor of SticsPriestleyTaylorStd component
    /// </summary>
    public SticsPriestleyTaylorStdComponent() {}

    //Declaration of the associated strategies
    NetRadiationEquivalentEvaporation _NetRadiationEquivalentEvaporation = new NetRadiationEquivalentEvaporation();
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    EquilibriumEvaporation _EquilibriumEvaporation = new EquilibriumEvaporation();
    PriestleyTaylorPotentialET _PriestleyTaylorPotentialET = new PriestleyTaylorPotentialET();

    /// <summary>
    /// Gets and sets the latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43
    /// </summary>
    [Description("latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43")] 
    [Units("MJ kg-1")] 
    public double latentHeat
    {
        get
        {
             return _NetRadiationEquivalentEvaporation.latentHeat; 
        }
        set
        {
            _NetRadiationEquivalentEvaporation.latentHeat = value;
            _PsychrometricConstantFromLatentHeat.latentHeat = value;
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
    /// Algorithm of SticsPriestleyTaylorStd component
    /// </summary>
    public void CalculateModel(SticsPriestleyTaylorStdState s,SticsPriestleyTaylorStdState s1,SticsPriestleyTaylorStdRate r,SticsPriestleyTaylorStdAuxiliary a,SticsPriestleyTaylorStdExogenous ex)
    {
        _NetRadiationEquivalentEvaporation.CalculateModel(s,s1, r, a, ex);
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _EquilibriumEvaporation.CalculateModel(s,s1, r, a, ex);
        _PriestleyTaylorPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPriestleyTaylorStd component
    /// </summary>
    public void Init(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPriestleyTaylorStd component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPriestleyTaylorStdComponent(SticsPriestleyTaylorStdComponent toCopy): this() // copy constructor 
    {
        latentHeat = toCopy.latentHeat;
        alphaPT = toCopy.alphaPT;
}
}