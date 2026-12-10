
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
    public class InsolationFraction : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public InsolationFraction()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 0.18;
            v1.Description = "offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            v1.Id = 0;
            v1.MaxValue = 1;
            v1.MinValue = 0;
            v1.Name = "angstromA";
            v1.Size = 1;
            v1.Units = "";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            VarInfo v2 = new VarInfo();
            v2.DefaultValue = 0.62;
            v2.Description = "slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            v2.Id = 0;
            v2.MaxValue = 1;
            v2.MinValue = 0;
            v2.Name = "angstromB";
            v2.Size = 1;
            v2.Units = "";
            v2.URL = "";
            v2.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v2.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v2);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "globalRadiation";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.globalRadiation).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.globalRadiation);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "extraterrestrialRadiation";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation);
            _inputs0_0.Add(pd2);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "insolationFraction";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.insolationFraction).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.insolationFraction);
            _outputs0_0.Add(pd3);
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
            get { return "Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET." ;}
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

        public double angstromA
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("angstromA");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'angstromA' not found (or found null) in strategy 'InsolationFraction'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("angstromA");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'angstromA' not found in strategy 'InsolationFraction'");
            }
        }
        public double angstromB
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("angstromB");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'angstromB' not found (or found null) in strategy 'InsolationFraction'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("angstromB");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'angstromB' not found in strategy 'InsolationFraction'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            angstromAVarInfo.Name = "angstromA";
            angstromAVarInfo.Description = "offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            angstromAVarInfo.MaxValue = 1;
            angstromAVarInfo.MinValue = 0;
            angstromAVarInfo.DefaultValue = 0.18;
            angstromAVarInfo.Units = "";
            angstromAVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            angstromBVarInfo.Name = "angstromB";
            angstromBVarInfo.Description = "slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90";
            angstromBVarInfo.MaxValue = 1;
            angstromBVarInfo.MinValue = 0;
            angstromBVarInfo.DefaultValue = 0.62;
            angstromBVarInfo.Units = "";
            angstromBVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _angstromAVarInfo = new VarInfo();
        public static VarInfo angstromAVarInfo
        {
            get { return _angstromAVarInfo;} 
        }

        private static VarInfo _angstromBVarInfo = new VarInfo();
        public static VarInfo angstromBVarInfo
        {
            get { return _angstromBVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.insolationFraction.CurrentValue=a.insolationFraction;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.insolationFraction);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.insolationFraction.ValueType)){prc.AddCondition(r5);}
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
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.globalRadiation.CurrentValue=ex.globalRadiation;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation.CurrentValue=a.extraterrestrialRadiation;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.globalRadiation);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.globalRadiation.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation.ValueType)){prc.AddCondition(r2);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromA")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("angstromB")));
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

        private double _angstromA;
        public double angstromA
    {
        get { return this._angstromA; }
        set { this._angstromA= value; } 
    }
        private double _angstromB;
        public double angstromB
    {
        get { return this._angstromB; }
        set { this._angstromB= value; } 
    }
    /// <summary>
    /// Constructor of the InsolationFraction component")
    /// </summary>  
    public InsolationFraction() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
        {
            //- Name: InsolationFraction -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Relative insolation fraction
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    //            * Institution: INRAE
    //            * ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
    //            * ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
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
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 60
    //                          ** default : 20.199
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromA
    //                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.18
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromB
    //                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.62
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: insolationFraction
    //                          ** description : relative insolation fraction; STICS fracinsol
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
            double globalRadiation = ex.globalRadiation;
            double extraterrestrialRadiation = a.extraterrestrialRadiation;
            double insolationFraction;
            insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB;
            insolationFraction = Math.Max(insolationFraction, 0.0);
            insolationFraction = Math.Min(insolationFraction, 1.0);
            a.insolationFraction= insolationFraction;
        }
    }
}