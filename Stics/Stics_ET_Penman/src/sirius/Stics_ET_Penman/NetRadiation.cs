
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
using SiriusQualitySticsPenman.DomainClass;
namespace SiriusQualitySticsPenman.Strategies
{
    public class NetRadiation : IStrategySiriusQualitySticsPenman
    {
        public NetRadiation()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 0.2;
            v1.Description = "surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23";
            v1.Id = 0;
            v1.MaxValue = 1;
            v1.MinValue = 0;
            v1.Name = "albedo";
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
            pd1.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd1.PropertyName = "globalRadiation";
            pd1.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd2.PropertyName = "meanTemperature";
            pd2.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous);
            pd3.PropertyName = "vapourPressure";
            pd3.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd4.PropertyName = "insolationFraction";
            pd4.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
            _inputs0_0.Add(pd4);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd5.PropertyName = "netLongwaveRadiation";
            pd5.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
            _outputs0_0.Add(pd5);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary);
            pd6.PropertyName = "netRadiation";
            pd6.PropertyType = (SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
            _outputs0_0.Add(pd6);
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
            get { return "Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit." ;}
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
            return new List<Type>() {  typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState),  typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanState), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanRate), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary), typeof(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous)};
        }

        // Getter and setters for the value of the parameters of the strategy. The actual parameters are stored into the ModelingOptionsManager of the strategy.

        public double albedo
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("albedo");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'albedo' not found (or found null) in strategy 'NetRadiation'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("albedo");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'albedo' not found in strategy 'NetRadiation'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            albedoVarInfo.Name = "albedo";
            albedoVarInfo.Description = "surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23";
            albedoVarInfo.MaxValue = 1;
            albedoVarInfo.MinValue = 0;
            albedoVarInfo.DefaultValue = 0.2;
            albedoVarInfo.Units = "";
            albedoVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _albedoVarInfo = new VarInfo();
        public static VarInfo albedoVarInfo
        {
            get { return _albedoVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.CurrentValue=a.netLongwaveRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.CurrentValue=a.netRadiation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netLongwaveRadiation.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.netRadiation.ValueType)){prc.AddCondition(r7);}
                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.CurrentValue=ex.meanTemperature;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.CurrentValue=ex.vapourPressure;
                SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.CurrentValue=a.insolationFraction;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.meanTemperature.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenousVarInfo.vapourPressure.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliaryVarInfo.insolationFraction.ValueType)){prc.AddCondition(r4);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("albedo")));
                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in strategy " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "SiriusQuality.SticsPenman, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySticsPenman.DomainClass.SticsPenmanState s,SiriusQualitySticsPenman.DomainClass.SticsPenmanState s1,SiriusQualitySticsPenman.DomainClass.SticsPenmanRate r,SiriusQualitySticsPenman.DomainClass.SticsPenmanAuxiliary a,SiriusQualitySticsPenman.DomainClass.SticsPenmanExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySticsPenman, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private double _albedo;
        public double albedo
    {
        get { return this._albedo; }
        set { this._albedo= value; } 
    }
    /// <summary>
    /// Constructor of the NetRadiation component")
    /// </summary>  
    public NetRadiation() { }
    
        public void  CalculateModel(SticsPenmanState s, SticsPenmanState s1, SticsPenmanRate r, SticsPenmanAuxiliary a, SticsPenmanExogenous ex)
        {
            //- Name: NetRadiation -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Net radiation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 63 (Brunt net longwave Rglo) and l. 64 (rnetpen = (1 - 0.2) * trg - Rglo)
    //            * Institution: INRAE
    //            * ExtendedDescription: Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.
    //            * ShortDescription: Net radiation as the shortwave balance minus a Brunt-type net longwave loss, which STICS names Rglo. Reported as NETRAD in the AgMIP ET2 protocol, in the same unit.
            //- inputs:
    //            * name: globalRadiation
    //                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 50
    //                          ** default : 10.0
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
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
    //            * name: vapourPressure
    //                          ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 100
    //                          ** default : 10.0
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: insolationFraction
    //                          ** description : relative insolation fraction; STICS fracinsol
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.5082
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: albedo
    //                          ** description : surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.2
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: netLongwaveRadiation
    //                          ** description : net outgoing longwave radiation; STICS Rglo
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 30
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: netRadiation
    //                          ** description : net radiation; STICS rnetpen, protocol NETRAD
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : -20
    //                          ** max : 40
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
            double globalRadiation = ex.globalRadiation;
            double meanTemperature = ex.meanTemperature;
            double vapourPressure = ex.vapourPressure;
            double insolationFraction = a.insolationFraction;
            double netLongwaveRadiation;
            double netRadiation;
            netLongwaveRadiation = 4.9e-9 * (Math.Pow((meanTemperature + 273.16), 4) * (0.1 + (0.9 * insolationFraction)) * (0.56 - (0.08 * Math.Sqrt(vapourPressure))));
            netRadiation = (1.0 - albedo) * globalRadiation - netLongwaveRadiation;
            a.netLongwaveRadiation= netLongwaveRadiation;
            a.netRadiation= netRadiation;
        }
    }
}