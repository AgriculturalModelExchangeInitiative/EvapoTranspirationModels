
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanOriginal.DomainClass
                                {
                                    public class SticsPenmanOriginalExogenousVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _meanTemperature = new VarInfo();
                                        static VarInfo _vapourPressure = new VarInfo();
                                        static VarInfo _dayOfYear = new VarInfo();
                                        static VarInfo _globalRadiation = new VarInfo();
                                        static VarInfo _windSpeed = new VarInfo();

                                        static SticsPenmanOriginalExogenousVarInfo()
                                        {
                                            SticsPenmanOriginalExogenousVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanOriginalExogenous Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanOriginalExogenous";}
                                        }

                                        public static  VarInfo meanTemperature
                                        {
                                            get { return _meanTemperature;}
                                        }

                                        public static  VarInfo vapourPressure
                                        {
                                            get { return _vapourPressure;}
                                        }

                                        public static  VarInfo dayOfYear
                                        {
                                            get { return _dayOfYear;}
                                        }

                                        public static  VarInfo globalRadiation
                                        {
                                            get { return _globalRadiation;}
                                        }

                                        public static  VarInfo windSpeed
                                        {
                                            get { return _windSpeed;}
                                        }

                                        static void DescribeVariables()
                                        {
                                            _meanTemperature.Name = "meanTemperature";
                                            _meanTemperature.Description = "mean air temperature of the day; STICS tmoy, protocol TAVD";
                                            _meanTemperature.MaxValue = 60;
                                            _meanTemperature.MinValue = -50;
                                            _meanTemperature.DefaultValue = 15.0;
                                            _meanTemperature.Units = "degC";
                                            _meanTemperature.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _vapourPressure.Name = "vapourPressure";
                                            _vapourPressure.Description = "vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)";
                                            _vapourPressure.MaxValue = 100;
                                            _vapourPressure.MinValue = 0;
                                            _vapourPressure.DefaultValue = 10.0;
                                            _vapourPressure.Units = "mbar";
                                            _vapourPressure.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _dayOfYear.Name = "dayOfYear";
                                            _dayOfYear.Description = "day of year, 1 to 366; STICS reads it from the simulation date";
                                            _dayOfYear.MaxValue = 366;
                                            _dayOfYear.MinValue = 1;
                                            _dayOfYear.DefaultValue = 1;
                                            _dayOfYear.Units = "d";
                                            _dayOfYear.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

                                            _globalRadiation.Name = "globalRadiation";
                                            _globalRadiation.Description = "global incident shortwave radiation; STICS trg, protocol SRAD";
                                            _globalRadiation.MaxValue = 50;
                                            _globalRadiation.MinValue = 0;
                                            _globalRadiation.DefaultValue = 10.0;
                                            _globalRadiation.Units = "MJ m-2 d-1";
                                            _globalRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                            _windSpeed.Name = "windSpeed";
                                            _windSpeed.Description = "wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here";
                                            _windSpeed.MaxValue = 50;
                                            _windSpeed.MinValue = 0;
                                            _windSpeed.DefaultValue = 2.0;
                                            _windSpeed.Units = "m s-1";
                                            _windSpeed.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }