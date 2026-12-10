
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       
using SiriusQualitySticsPriestleyTaylorStd.DomainClass;
namespace SiriusQualitySticsPriestleyTaylorStd.Strategies
{
    public class LatentHeatOfVaporization : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public LatentHeatOfVaporization()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = -1D;
            v1.Description = "true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does";
            v1.Id = 0;
            v1.MaxValue = -1D;
            v1.MinValue = -1D;
            v1.Name = "prescribeLatentHeat";
            v1.Size = 1;
            v1.Units = "";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Boolean");
            _parameters0_0.Add(v1);
            VarInfo v2 = new VarInfo();
            v2.DefaultValue = 2.45;
            v2.Description = "latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43";
            v2.Id = 0;
            v2.MaxValue = 3;
            v2.MinValue = 2;
            v2.Name = "latentHeatPrescribed";
            v2.Size = 1;
            v2.Units = "MJ kg-1";
            v2.URL = "";
            v2.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v2.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v2);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "meanTemperature";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "latentHeat";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat);
            _outputs0_0.Add(pd2);
            mo0_0.Outputs=_outputs0_0;
            //Associated strategies
            List<string> lAssStrat0_0 = new List<string>();
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            //Adding the modeling options to the modeling options manager
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();

        }

        public string Description
        {
            get { return "Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1." ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "INRAE "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState),  typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary), typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.

        public bool prescribeLatentHeat
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("prescribeLatentHeat");
                if (vi != null && vi.CurrentValue!=null) return (bool)vi.CurrentValue ;
                else throw new Exception("Parameter 'prescribeLatentHeat' not found (or found null) in strategy 'LatentHeatOfVaporization'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("prescribeLatentHeat");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'prescribeLatentHeat' not found in strategy 'LatentHeatOfVaporization'");
            }
        }
        public double latentHeatPrescribed
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("latentHeatPrescribed");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'latentHeatPrescribed' not found (or found null) in strategy 'LatentHeatOfVaporization'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("latentHeatPrescribed");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'latentHeatPrescribed' not found in strategy 'LatentHeatOfVaporization'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            prescribeLatentHeatVarInfo.Name = "prescribeLatentHeat";
            prescribeLatentHeatVarInfo.Description = "true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does";
            prescribeLatentHeatVarInfo.MaxValue = -1D;
            prescribeLatentHeatVarInfo.MinValue = -1D;
            prescribeLatentHeatVarInfo.DefaultValue = -1D;
            prescribeLatentHeatVarInfo.Units = "";
            prescribeLatentHeatVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Boolean");

            latentHeatPrescribedVarInfo.Name = "latentHeatPrescribed";
            latentHeatPrescribedVarInfo.Description = "latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43";
            latentHeatPrescribedVarInfo.MaxValue = 3;
            latentHeatPrescribedVarInfo.MinValue = 2;
            latentHeatPrescribedVarInfo.DefaultValue = 2.45;
            latentHeatPrescribedVarInfo.Units = "MJ kg-1";
            latentHeatPrescribedVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _prescribeLatentHeatVarInfo = new VarInfo();
        public static VarInfo prescribeLatentHeatVarInfo
        {
            get { return _prescribeLatentHeatVarInfo;} 
        }

        private static VarInfo _latentHeatPrescribedVarInfo = new VarInfo();
        public static VarInfo latentHeatPrescribedVarInfo
        {
            get { return _latentHeatPrescribedVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat.CurrentValue=a.latentHeat;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.latentHeat.ValueType)){prc.AddCondition(r4);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r1);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("prescribeLatentHeat")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latentHeatPrescribed")));
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPriestleyTaylorStd, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPriestleyTaylorStd, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private bool _prescribeLatentHeat;
        public bool prescribeLatentHeat
    {
        get { return this._prescribeLatentHeat; }
        set { this._prescribeLatentHeat= value; } 
    }
        private double _latentHeatPrescribed;
        public double latentHeatPrescribed
    {
        get { return this._latentHeatPrescribed; }
        set { this._latentHeatPrescribed= value; } 
    }
    /// <summary>
    /// Constructor of the LatentHeatOfVaporization component")
    /// </summary>  
    public LatentHeatOfVaporization() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
        {
            //- Name: LatentHeatOfVaporization -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Latent heat of vaporisation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    //            * Institution: INRAE
    //            * ExtendedDescription: Latent heat of vaporisation of water, in MJ kg-1. STICS computes it as the linear function of air temperature L = (2500840 - 2358.6 * T) * 1e-6 (utilities/climate/calpenman.f90 l. 58), so it is not a parameter there and cannot be set from an input file. The AgMIP ET2 sensitivity analysis nevertheless asks for lambda to be held at 2.45, 2.49 and 2.43 MJ kg-1, so this component exposes a boolean prescribeLatentHeat together with latentHeatPrescribed. The default is false, which reproduces native STICS exactly; a caller that wants a prescribed lambda must say so explicitly, and no lambda level is silently substituted. Note that overriding lambda here does not propagate to the psychrometric constant, which carries its own lumped latent heat in the literal 0.65, nor to the Priestley-Taylor net radiation, which divides by a hard-coded 2.5 MJ kg-1.
    //            * ShortDescription: Latent heat of vaporisation of water, which STICS makes a linear function of air temperature. Setting prescribeLatentHeat imposes a fixed value instead, which is the only way to vary lambda in this formulation.
            //- inputs:
    //            * name: meanTemperature
    //                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : -50
    //                          ** max : 60
    //                          ** default : 15.0
    //                          ** unit : degC
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: prescribeLatentHeat
    //                          ** description : true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : BOOLEAN
    //                          ** default : false
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: latentHeatPrescribed
    //                          ** description : latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 2
    //                          ** max : 3
    //                          ** default : 2.45
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: latentHeat
    //                          ** description : latent heat of vaporisation; STICS L
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 2
    //                          ** max : 3
    //                          ** unit : MJ kg-1
    //                          ** uri : https://github.com/SticsRPacks
            double meanTemperature = ex.meanTemperature;
            double latentHeat;
            double LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0;
            double LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6;
            double JOULE_TO_MEGAJOULE = 1.0e-6;
            if (prescribeLatentHeat)
            {
                latentHeat = latentHeatPrescribed;
            }
            else
            {
                latentHeat = (LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * meanTemperature)) * JOULE_TO_MEGAJOULE;
            }
            a.latentHeat= latentHeat;
        }
    }
}