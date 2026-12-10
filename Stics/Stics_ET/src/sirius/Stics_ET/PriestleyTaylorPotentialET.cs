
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
    public class PriestleyTaylorPotentialET : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public PriestleyTaylorPotentialET()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 1.26;
            v1.Description = "Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40";
            v1.Id = 0;
            v1.MaxValue = 3;
            v1.MinValue = 0;
            v1.Name = "alphaPT";
            v1.Size = 1;
            v1.Units = "";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd1.PropertyName = "equilibriumEvaporation";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate);
            pd2.PropertyName = "potentialEvapotranspiration";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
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
            get { return "Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX." ;}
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

        public double alphaPT
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("alphaPT");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'alphaPT' not found (or found null) in strategy 'PriestleyTaylorPotentialET'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("alphaPT");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'alphaPT' not found in strategy 'PriestleyTaylorPotentialET'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            alphaPTVarInfo.Name = "alphaPT";
            alphaPTVarInfo.Description = "Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40";
            alphaPTVarInfo.MaxValue = 3;
            alphaPTVarInfo.MinValue = 0;
            alphaPTVarInfo.DefaultValue = 1.26;
            alphaPTVarInfo.Units = "";
            alphaPTVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _alphaPTVarInfo = new VarInfo();
        public static VarInfo alphaPTVarInfo
        {
            get { return _alphaPTVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r3);}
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
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r1);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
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

        private double _alphaPT;
        public double alphaPT
    {
        get { return this._alphaPT; }
        set { this._alphaPT= value; } 
    }
    /// <summary>
    /// Constructor of the PriestleyTaylorPotentialET component")
    /// </summary>  
    public PriestleyTaylorPotentialET() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
        {
            //- Name: PriestleyTaylorPotentialET -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Priestley-Taylor potential evapotranspiration
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: initializations/iniclim.f90 l. 469 (etp_PT_day = eeq * P_alphapt) and l. 480-483 (clamp to 0); the P_codeetp == ETP_PT branch is l. 471-484
    //            * Institution: INRAE
    //            * ExtendedDescription: Potential evapotranspiration after Priestley and Taylor, in mm d-1, as the one multiplication tetp = eeq * P_alphapt applied to the equilibrium evaporation, then floored at zero (initializations/iniclim.f90 l. 469 and l. 480-483, inside the P_codeetp == ETP_PT branch at l. 471-484; STICS emits history message 202 when the floor is applied). P_alphapt is a STICS station parameter, 1.26 by default, and it is the only place where the advective part of the evaporative demand is represented in this path: there is no vapour pressure deficit and no wind speed anywhere in the chain. The result is a potential evapotranspiration, not a reference-crop ET0; no plant height, LAI or canopy resistance enters it. Unlike the Penman path, this one is sensitive to the protocol ALPHA levels, by construction linearly so. AgMIP ET2 module code STPTXX.
    //            * ShortDescription: Priestley-Taylor potential evapotranspiration, the STICS P_codeetp = 4 path: the equilibrium evaporation times alpha, floored at zero. AgMIP ET2 module code STPTXX.
            //- inputs:
    //            * name: equilibriumEvaporation
    //                          ** description : equilibrium evaporation; STICS eeq
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : -10
    //                          ** max : 30
    //                          ** default : 1.2082
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: alphaPT
    //                          ** description : Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 3
    //                          ** default : 1.26
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: potentialEvapotranspiration
    //                          ** description : Priestley-Taylor potential evapotranspiration; STICS tetp
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : rate
    //                          ** min : 0
    //                          ** max : 30
    //                          ** unit : mm d-1
    //                          ** uri : https://github.com/SticsRPacks
            double equilibriumEvaporation = a.equilibriumEvaporation;
            double potentialEvapotranspiration;
            potentialEvapotranspiration = priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT);
            r.potentialEvapotranspiration = potentialEvapotranspiration;
        }
        public static double priestley_taylor_from_equilibrium(double equilibrium_evaporation, double alpha_pt)
        {
            double res_cyml;
            res_cyml = Math.Max(equilibrium_evaporation * alpha_pt, 0.0);
            return res_cyml;
        }
    }
}