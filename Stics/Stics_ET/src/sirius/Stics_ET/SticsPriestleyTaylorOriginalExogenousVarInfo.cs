
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPriestleyTaylorOriginal.DomainClass
                                {
                                    public class SticsPriestleyTaylorOriginalExogenousVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _meanTemperature = new VarInfo();
                                        static VarInfo _globalRadiation = new VarInfo();

                                        static SticsPriestleyTaylorOriginalExogenousVarInfo()
                                        {
                                            SticsPriestleyTaylorOriginalExogenousVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPriestleyTaylorOriginalExogenous Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPriestleyTaylorOriginalExogenous";}
                                        }

                                        public static  VarInfo meanTemperature
                                        {
                                            get { return _meanTemperature;}
                                        }

                                        public static  VarInfo globalRadiation
                                        {
                                            get { return _globalRadiation;}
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

                                            _globalRadiation.Name = "globalRadiation";
                                            _globalRadiation.Description = "global incident shortwave radiation; STICS trg, protocol SRAD";
                                            _globalRadiation.MaxValue = 50;
                                            _globalRadiation.MinValue = 0;
                                            _globalRadiation.DefaultValue = 10.0;
                                            _globalRadiation.Units = "MJ m-2 d-1";
                                            _globalRadiation.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

                                        }

                                    }
                                }