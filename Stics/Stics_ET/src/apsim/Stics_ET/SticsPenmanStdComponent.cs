using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SticsPenmanStd component
/// </summary>
public class SticsPenmanStdComponent 
{

    /// <summary>
    ///  constructor of SticsPenmanStd component
    /// </summary>
    public SticsPenmanStdComponent() {}

    //Declaration of the associated strategies
    PsychrometricConstantFromLatentHeat _PsychrometricConstantFromLatentHeat = new PsychrometricConstantFromLatentHeat();
    PenmanPotentialET _PenmanPotentialET = new PenmanPotentialET();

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
            _PenmanPotentialET.latentHeat = value;
        }
    }

    /// <summary>
    /// Algorithm of SticsPenmanStd component
    /// </summary>
    public void CalculateModel(SticsPenmanStdState s,SticsPenmanStdState s1,SticsPenmanStdRate r,SticsPenmanStdAuxiliary a,SticsPenmanStdExogenous ex)
    {
        _PsychrometricConstantFromLatentHeat.CalculateModel(s,s1, r, a, ex);
        _PenmanPotentialET.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SticsPenmanStd component
    /// </summary>
    public void Init(SticsPenmanStdState s, SticsPenmanStdState s1, SticsPenmanStdRate r, SticsPenmanStdAuxiliary a, SticsPenmanStdExogenous ex)
    {
    }

    /// <summary>
    /// constructor copy of SticsPenmanStd component
    /// </summary>
    /// <param name="toCopy"></param>
    public SticsPenmanStdComponent(SticsPenmanStdComponent toCopy): this() // copy constructor 
    {
        latentHeat = toCopy.latentHeat;
}
}