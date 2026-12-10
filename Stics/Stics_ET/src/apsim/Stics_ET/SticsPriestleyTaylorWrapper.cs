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
///  This class encapsulates the SticsPriestleyTaylorComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SticsPriestleyTaylorWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SticsPriestleyTaylorState s;
    private SticsPriestleyTaylorState s1;
    private SticsPriestleyTaylorRate r;
    private SticsPriestleyTaylorAuxiliary a;
    private SticsPriestleyTaylorExogenous ex;
    private SticsPriestleyTaylorComponent sticspriestleytaylorComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SticsPriestleyTaylorComponent
    /// </summary>
    public SticsPriestleyTaylorWrapper()
    {
        s = new SticsPriestleyTaylorState();
        s1 = new SticsPriestleyTaylorState();
        r = new SticsPriestleyTaylorRate();
        a = new SticsPriestleyTaylorAuxiliary();
        ex = new SticsPriestleyTaylorExogenous();
        sticspriestleytaylorComponent = new SticsPriestleyTaylorComponent();
    }

    /// <summary>
    ///  The get method of the Priestley-Taylor potential evapotranspiration; STICS tetp output variable
    /// </summary>
    [Description("Priestley-Taylor potential evapotranspiration; STICS tetp")]
    [Units("mm d-1")]
    public double potentialEvapotranspiration{ get { return r.potentialEvapotranspiration;}} 
     

    /// <summary>
    ///  The get method of the psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 output variable
    /// </summary>
    [Description("psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10")]
    [Units("mbar degC-1")]
    public double psychrometricConstant{ get { return a.psychrometricConstant;}} 
     

    /// <summary>
    ///  The get method of the slope of the saturation vapour pressure curve; STICS delt or deltat output variable
    /// </summary>
    [Description("slope of the saturation vapour pressure curve; STICS delt or deltat")]
    [Units("mbar degC-1")]
    public double slopeVapourPressure{ get { return a.slopeVapourPressure;}} 
     

    /// <summary>
    ///  The get method of the net radiation expressed as a water depth; STICS rnet in calceeq.f90 output variable
    /// </summary>
    [Description("net radiation expressed as a water depth; STICS rnet in calceeq.f90")]
    [Units("mm d-1")]
    public double netRadiationEquivalentEvaporation{ get { return a.netRadiationEquivalentEvaporation;}} 
     

    /// <summary>
    ///  The get method of the equilibrium evaporation; STICS eeq output variable
    /// </summary>
    [Description("equilibrium evaporation; STICS eeq")]
    [Units("mm d-1")]
    public double equilibriumEvaporation{ get { return a.equilibriumEvaporation;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SticsPriestleyTaylorComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SticsPriestleyTaylorWrapper(SticsPriestleyTaylorWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SticsPriestleyTaylorState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SticsPriestleyTaylorRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SticsPriestleyTaylorAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SticsPriestleyTaylorExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            sticspriestleytaylorComponent = (toCopy.sticspriestleytaylorComponent != null) ? new SticsPriestleyTaylorComponent(toCopy.sticspriestleytaylorComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SticsPriestleyTaylorComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        sticspriestleytaylorComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SticsPriestleyTaylorComponent
    /// </summary>
    private void loadParameters()
    {
        sticspriestleytaylorComponent.latentHeat = 2.45; 
        sticspriestleytaylorComponent.albedo = 0.20; 
        sticspriestleytaylorComponent.transmissionCoefficient = 0.72; 
        sticspriestleytaylorComponent.netLongwaveConstant = 0.9504; 
        sticspriestleytaylorComponent.alphaPT = 1.26; 
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SticsPriestleyTaylorComponent
    /// </summary>
    private void setExogenous()
    {
        ex.meanTemperature = 15.0;
        ex.globalRadiation = 10.0;
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        sticspriestleytaylorComponent.CalculateModel(s,s1, r, a, ex);
    }

}