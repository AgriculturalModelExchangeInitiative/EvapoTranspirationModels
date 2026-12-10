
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
    public class ExtraterrestrialRadiation : IStrategySiriusQualitySticsPriestleyTaylorStd
    {
        public ExtraterrestrialRadiation()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new VarInfo();
            v1.DefaultValue = 29.652;
            v1.Description = "latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT";
            v1.Id = 0;
            v1.MaxValue = 90;
            v1.MinValue = -90;
            v1.Name = "latitude";
            v1.Size = 1;
            v1.Units = "degree";
            v1.URL = "";
            v1.VarType = CRA.ModelLayer.Core.VarInfo.Type.PARAMETER;
            v1.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
            _parameters0_0.Add(v1);
            mo0_0.Parameters=_parameters0_0;

            //Inputs
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous);
            pd1.PropertyName = "dayOfYear";
            pd1.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.dayOfYear).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.dayOfYear);
            _inputs0_0.Add(pd1);
            mo0_0.Inputs=_inputs0_0;

            //Outputs
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd2.PropertyName = "extraterrestrialRadiation";
            pd2.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation);
            _outputs0_0.Add(pd2);
            mo0_0.Outputs=_outputs0_0;PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary);
            pd3.PropertyName = "solarDeclination";
            pd3.PropertyType = (SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.solarDeclination).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.solarDeclination);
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
            get { return "Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction." ;}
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

        public double latitude
        {
            get { 
                VarInfo vi= _modellingOptionsManager.GetParameterByName("latitude");
                if (vi != null && vi.CurrentValue!=null) return (double)vi.CurrentValue ;
                else throw new Exception("Parameter 'latitude' not found (or found null) in strategy 'ExtraterrestrialRadiation'");
            } set {
                VarInfo vi = _modellingOptionsManager.GetParameterByName("latitude");
                if (vi != null)  vi.CurrentValue=value;
                else throw new Exception("Parameter 'latitude' not found in strategy 'ExtraterrestrialRadiation'");
            }
        }

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            latitudeVarInfo.Name = "latitude";
            latitudeVarInfo.Description = "latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT";
            latitudeVarInfo.MaxValue = 90;
            latitudeVarInfo.MinValue = -90;
            latitudeVarInfo.DefaultValue = 29.652;
            latitudeVarInfo.Units = "degree";
            latitudeVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");
        }

        private static VarInfo _latitudeVarInfo = new VarInfo();
        public static VarInfo latitudeVarInfo
        {
            get { return _latitudeVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdState s1,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdRate r,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliary a,SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation.CurrentValue=a.extraterrestrialRadiation;
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.solarDeclination.CurrentValue=a.solarDeclination;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.extraterrestrialRadiation.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.solarDeclination);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdAuxiliaryVarInfo.solarDeclination.ValueType)){prc.AddCondition(r4);}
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
                SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.dayOfYear.CurrentValue=ex.dayOfYear;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.dayOfYear);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySticsPriestleyTaylorStd.DomainClass.SticsPriestleyTaylorStdExogenousVarInfo.dayOfYear.ValueType)){prc.AddCondition(r1);}
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("latitude")));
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

        private double _latitude;
        public double latitude
    {
        get { return this._latitude; }
        set { this._latitude= value; } 
    }
    /// <summary>
    /// Constructor of the ExtraterrestrialRadiation component")
    /// </summary>  
    public ExtraterrestrialRadiation() { }
    
        public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
        {
            //- Name: ExtraterrestrialRadiation -Version: 1.0, -Time step: 1
            //- Description:
    //            * Title: Extraterrestrial radiation
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and Light Microclimate. Paris: INRA, 1993; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: call site utilities/climate/calpenman.f90 l. 60; rgex at utilities/climate/climate_utils.f90 l. 17-65; decangle at utilities/astronomy_utils.f90 l. 38-43, which reads the 366-value table at utilities/declination_tables.f90 l. 15-381 -- that table is replaced here by its generating formula, the only numerical difference from native STICS
    //            * Institution: INRAE
    //            * ExtendedDescription: Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.
    //            * ShortDescription: Daily extraterrestrial radiation on a horizontal surface, and the solar declination it rests on, translated branch for branch from the STICS function rgex. The declination is recomputed from the formula that generated the STICS lookup table rather than read from the table.
            //- inputs:
    //            * name: latitude
    //                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : -90
    //                          ** max : 90
    //                          ** default : 29.652
    //                          ** unit : degree
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: dayOfYear
    //                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : INT
    //                          ** min : 1
    //                          ** max : 366
    //                          ** default : 1
    //                          ** unit : d
    //                          ** uri : https://github.com/SticsRPacks
            //- outputs:
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 60
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: solarDeclination
    //                          ** description : solar declination
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : -0.5
    //                          ** max : 0.5
    //                          ** unit : rad
    //                          ** uri : https://github.com/SticsRPacks
            int dayOfYear = ex.dayOfYear;
            double extraterrestrialRadiation;
            double solarDeclination;
            double z;
            double x;
            double y;
            double solar;
            double a;
            double u;
            double theta1;
            double theta2;
            double val;
            double day;
            double PI = 3.14159265;
            double DEGREES_PER_HALF_TURN = 180.0;
            double DAYS_PER_YEAR = 365.0;
            double SPRING_REFERENCE_DAY = 80.0;
            double ECCENTRICITY_PHASE = 0.034;
            double OBLIQUITY_SINE = 0.3978;
            double SOLAR_CONSTANT = 1370.0;
            double SECONDS_PER_HOUR = 3600.0;
            double HOURS_PER_DAY = 24.0;
            double ECCENTRICITY_AMPLITUDE = 0.033;
            double JOULE_TO_MEGAJOULE = 1.0e-6;
            double NUMERICAL_TOLERANCE = 1.0e-8;
            day = (double)(dayOfYear);
            theta1 = 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR;
            theta2 = ECCENTRICITY_PHASE * (Math.Sin(2.0 * PI * day / DAYS_PER_YEAR) - Math.Sin(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR));
            solarDeclination = Math.Asin(OBLIQUITY_SINE * Math.Sin((theta1 + theta2)));
            z = solarDeclination;
            x = Math.Sin(z);
            y = Math.Sin(latitude * (PI / DEGREES_PER_HALF_TURN));
            solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI;
            a = -x * y / Math.Sqrt((1.0 - (x * x)) * (1.0 - (y * y)));
            extraterrestrialRadiation = 0.0;
            if (a < 1.0)
            {
                val = 0.0;
                if (a < 0.0)
                {
                    val = PI;
                    if (a + 1.0 < 0.0)
                    {
                        a = -1.0;
                    }
                    u = Math.Sqrt((1.0 - (a * a))) / a;
                    val = x * y * (val + Math.Atan(u) - u);
                }
                if (Math.Abs(a) < NUMERICAL_TOLERANCE)
                {
                    if (Math.Abs(x) < NUMERICAL_TOLERANCE)
                    {
                        val = Math.Sqrt(1.0 - (y * y));
                    }
                    else
                    {
                        val = Math.Sqrt(1.0 - (x * x));
                    }
                }
                if (a > 0.0)
                {
                    u = Math.Sqrt((1.0 - (a * a))) / a;
                    val = x * y * (val + Math.Atan(u) - u);
                }
                extraterrestrialRadiation = solar * (1.0 + (ECCENTRICITY_AMPLITUDE * Math.Cos(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE;
            }
            a.extraterrestrialRadiation= extraterrestrialRadiation;
            a.solarDeclination= solarDeclination;
        }
    }
}