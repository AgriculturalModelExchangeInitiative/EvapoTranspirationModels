
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualityEvapotranspiration.DomainClass
                                {
                                    public class EvapotranspirationRateVarInfo : IVarInfoClass
                                    {

                                        static EvapotranspirationRateVarInfo()
                                        {
                                            EvapotranspirationRateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "EvapotranspirationRate Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "EvapotranspirationRate";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }