"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToNetRadiationEquivalentEvaporation(Step):
    """Map inputs required by NetRadiationEquivalentEvaporation."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'netRadiation': {'Description': 'net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.stics_priestley_taylor_std.inputs.netRadiation'}, 'latentHeat': {'Description': 'latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}}

    def getoutputslist(self):
        return {'NetRadiationEquivalentEvaporation.netRadiation': {'Description': 'net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux', 'Type': 'Number', 'UnitOfMeasure': 'MJ m-2 d-1', 'StatusVariable': 'status.net_radiation_equivalent_evaporation.inputs.netRadiation'}, 'NetRadiationEquivalentEvaporation.latentHeat': {'Description': 'latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'net_radiation_equivalent_evaporation'):
            status.net_radiation_equivalent_evaporation = Printable()
        model = status.net_radiation_equivalent_evaporation
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_std'):
            status.stics_priestley_taylor_std = Printable()
        model = status.stics_priestley_taylor_std
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['latentHeat'] = status.allparameters['latentHeat']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.net_radiation_equivalent_evaporation.inputs.netRadiation = status.stics_priestley_taylor_std.inputs.netRadiation
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.net_radiation_equivalent_evaporation.inputs.netRadiation = status.stics_priestley_taylor_std.inputs.netRadiation
        return status
