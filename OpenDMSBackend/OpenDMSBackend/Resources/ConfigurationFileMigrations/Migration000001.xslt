<?xml version="1.0" encoding="utf-8"?>
<!--
Switches on the rotation of the logfiles for existing installations:
Every logfile-target (LogFile) of every log-configuration gets a rotation-interval of one day (RotationInterval="P1D") and a retention-period of 7 days for its rotated logfiles (RetentionOfRotatedLogFilesInDays="7").
The logfile of the audit-log (AuditLogConfiguration) gets a retention-period of 3650 days (10 years) instead, because the audit-log has to stay traceable for a long time.
Background: Without this migration the logfiles of an existing installation would grow without limit, because the properties do not exist in its configuration-file and their default-values mean "no rotation" and "never remove".
The transformation is idempotent: A property which already exists (as attribute or as element) is not changed. The names are compared by their local name, so the namespaces of the serializer do not matter.
-->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="xml" indent="yes" encoding="utf-8"/>

  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()"/>
    </xsl:copy>
  </xsl:template>

  <xsl:template match="*[local-name()='LogFile'][parent::*[local-name()='LogTargets']]">
    <xsl:copy>
      <xsl:apply-templates select="@*"/>
      <xsl:if test="not(@*[local-name()='RotationInterval']) and not(*[local-name()='RotationInterval'])">
        <xsl:attribute name="RotationInterval">P1D</xsl:attribute>
      </xsl:if>
      <xsl:if test="not(@*[local-name()='RetentionOfRotatedLogFilesInDays']) and not(*[local-name()='RetentionOfRotatedLogFilesInDays'])">
        <xsl:attribute name="RetentionOfRotatedLogFilesInDays">
          <xsl:choose>
            <xsl:when test="ancestor::*[local-name()='AuditLogConfiguration']">3650</xsl:when>
            <xsl:otherwise>7</xsl:otherwise>
          </xsl:choose>
        </xsl:attribute>
      </xsl:if>
      <xsl:apply-templates select="node()"/>
    </xsl:copy>
  </xsl:template>
</xsl:stylesheet>
