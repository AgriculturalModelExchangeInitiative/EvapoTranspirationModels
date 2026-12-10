using APSIM.Shared.Utilities;
using Models.Climate;
using Models.Core;
using Models.Interfaces;
using Models.PMF;
using Models.Soils;
using Models.Surface;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models.Crop2ML;

/// <summary>
///  This class encapsulates the SticsPenmanStdComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SticsPenmanStdWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SticsPenmanStdState s;
    private SticsPenmanStdState s1;
    private SticsPenmanStdRate r;
    private SticsPenmanStdAuxiliary a;
    private SticsPenmanStdExogenous ex;
    private SticsPenmanStdComponent sticspenmanstdComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SticsPenmanStdComponent
    /// </summary>
    public SticsPenmanStdWrapper()
    {
        s = new SticsPenmanStdState();
        s1 = new SticsPenmanStdState();
        r = new SticsPenmanStdRate();
        a = new SticsPenmanStdAuxiliary();
        ex = new SticsPenmanStdExogenous();
        sticspenmanstdComponent = new SticsPenmanStdComponent();
    }

    /// <summary>
    ///  The get method of the Penman potential evapotranspiration; STICS etpp output variable
    /// </summary>
    [Description("Penman potential evapotranspiration; STICS etpp")]
    [Units("mm d-1")]
    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 output variable
    /// </summary>
    [Description("psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10")]
    [Units("mbar degC-1")]
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SticsPenmanStdComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPenmanStdWrapper(SticsPenmanStdWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SticsPenmanStdState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPenmanStdRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPenmanStdAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPenmanStdExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspenmanstdComponent = (toCopy.sticspenmanstdComponent != null) ? new SticsPenmanStdComponent(toCopy.sticspenmanstdComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SticsPenmanStdComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        sticspenmanstdComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SticsPenmanStdComponent
    /// </summary>
    private void loadParameters()
    {
        sticspenmanstdComponent.latentHeat = 2.45; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SticsPenmanStdComponent
    /// </summary>
    private void setExogenous()
    {
        ex.windSpeed = 2.0;
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        sticspenmanstdComponent.CalculateModel(s,s1, r, a, ex);
    }

}