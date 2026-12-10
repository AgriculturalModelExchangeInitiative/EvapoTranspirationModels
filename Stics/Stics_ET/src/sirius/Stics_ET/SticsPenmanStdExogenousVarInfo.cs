
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanStd.DomainClass
                                {
                                    public class SticsPenmanStdExogenousVarInfo : IVarInfoClass
                                    {
                                        static VarInfo _windSpeed = new VarInfo();

                                        static SticsPenmanStdExogenousVarInfo()
                                        {
                                            SticsPenmanStdExogenousVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanStdExogenous Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanStdExogenous";}
                                        }

                                        public static  VarInfo windSpeed
                                        {
                                            get { return _windSpeed;}
                                        }

                                        static void DescribeVariables()
                                        {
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