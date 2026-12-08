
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
using SticsPriestleyTaylor.DomainClass;
namespace SticsPriestleyTaylor.Strategies
{
    public class PriestleyTaylorPotentialET : IStrategySticsPriestleyTaylor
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
            pd1.DomainClassType = typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary);
            pd1.PropertyName = "equilibriumEvaporation";
            pd1.PropertyType = (SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate);
            pd2.PropertyName = "potentialEvapotranspiration";
            pd2.PropertyType = (SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration);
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
            return new List<Type>() {  typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState),  typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary), typeof(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous)};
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

        public string TestPostConditions(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration.CurrentValue=r.potentialEvapotranspiration;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration);
                if(r3.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRateVarInfo.potentialEvapotranspiration.ValueType)){prc.AddCondition(r3);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.CurrentValue=a.equilibriumEvaporation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliaryVarInfo.equilibriumEvaporation.ValueType)){prc.AddCondition(r1);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("alphaPT")));
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = ".SticsPriestleyTaylor, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a,SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SticsPriestleyTaylor, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorState s1, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorRate r, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorAuxiliary a, SticsPriestleyTaylor.DomainClass.SticsPriestleyTaylorExogenous ex)
        {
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