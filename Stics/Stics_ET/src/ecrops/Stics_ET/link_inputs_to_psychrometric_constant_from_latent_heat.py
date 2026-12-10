"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToPsychrometricConstantFromLatentHeat(Step):
    """Map inputs required by PsychrometricConstantFromLatentHeat."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'latentHeat': {'Description': 'latent heat of vaporisation; one of the three AgMIP ET2 treatment levels', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}}

    def getoutputslist(self):
        return {'PsychrometricConstantFromLatentHeat.latentHeat': {'Description': 'latent heat of vaporisation; one of the three AgMIP ET2 treatment levels', 'Type': 'Number', 'UnitOfMeasure': 'MJ kg-1', 'StatusVariable': "status.allparameters['latentHeat']"}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'psychrometric_constant_from_latent_heat'):
            status.psychrometric_constant_from_latent_heat = Printable()
        model = status.psychrometric_constant_from_latent_heat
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
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        return status
