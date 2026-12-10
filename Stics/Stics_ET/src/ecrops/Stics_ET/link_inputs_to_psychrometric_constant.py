"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToPsychrometricConstant(Step):
    """Map inputs required by PsychrometricConstant."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'atmosphericPressure': {'Description': 'atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': "status.allparameters['atmosphericPressure']"}}

    def getoutputslist(self):
        return {'PsychrometricConstant.atmosphericPressure': {'Description': 'atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': "status.allparameters['atmosphericPressure']"}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'psychrometric_constant'):
            status.psychrometric_constant = Printable()
        model = status.psychrometric_constant
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_original'):
            status.stics_priestley_taylor_original = Printable()
        model = status.stics_priestley_taylor_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        status.allparameters['atmosphericPressure'] = status.allparameters['atmosphericPressure']
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        return status
