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
///  This class encapsulates the SticsPriestleyTaylorStdComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SticsPriestleyTaylorStdWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SticsPriestleyTaylorStdState s;
    private SticsPriestleyTaylorStdState s1;
    private SticsPriestleyTaylorStdRate r;
    private SticsPriestleyTaylorStdAuxiliary a;
    private SticsPriestleyTaylorStdExogenous ex;
    private SticsPriestleyTaylorStdComponent sticspriestleytaylorstdComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SticsPriestleyTaylorStdComponent
    /// </summary>
    public SticsPriestleyTaylorStdWrapper()
    {
        s = new SticsPriestleyTaylorStdState();
        s1 = new SticsPriestleyTaylorStdState();
        r = new SticsPriestleyTaylorStdRate();
        a = new SticsPriestleyTaylorStdAuxiliary();
        ex = new SticsPriestleyTaylorStdExogenous();
        sticspriestleytaylorstdComponent = new SticsPriestleyTaylorStdComponent();
    }

    /// <summary>
    ///  The get method of the Priestley-Taylor potential evapotranspiration; STICS tetp output variable
    /// </summary>
    [Description("Priestley-Taylor potential evapotranspiration; STICS tetp")]
    [Units("mm d-1")]
    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the net radiation expressed as a water depth; STICS rnet in calceeq.f90 output variable
    /// </summary>
    [Description("net radiation expressed as a water depth; STICS rnet in calceeq.f90")]
    [Units("mm d-1")]
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     

    /// <summary>
    ///  The get method of the psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 output variable
    /// </summary>
    [Description("psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10")]
    [Units("mbar degC-1")]
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    /// <summary>
    ///  The get method of the equilibrium evaporation; STICS eeq output variable
    /// </summary>
    [Description("equilibrium evaporation; STICS eeq")]
    [Units("mm d-1")]
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SticsPriestleyTaylorStdComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorStdWrapper(SticsPriestleyTaylorStdWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SticsPriestleyTaylorStdState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPriestleyTaylorStdRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPriestleyTaylorStdAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPriestleyTaylorStdExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspriestleytaylorstdComponent = (toCopy.sticspriestleytaylorstdComponent != null) ? new SticsPriestleyTaylorStdComponent(toCopy.sticspriestleytaylorstdComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SticsPriestleyTaylorStdComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylorstdComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SticsPriestleyTaylorStdComponent
    /// </summary>
    private void loadParameters()
    {
        sticspriestleytaylorstdComponent.latentHeat = 2.5; 
        sticspriestleytaylorstdComponent.alphaPT = 1.26; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SticsPriestleyTaylorStdComponent
    /// </summary>
    private void setExogenous()
    {
        ex.netRadiation = 4.8096;
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        sticspriestleytaylorstdComponent.CalculateModel(s,s1, r, a, ex);
    }

}