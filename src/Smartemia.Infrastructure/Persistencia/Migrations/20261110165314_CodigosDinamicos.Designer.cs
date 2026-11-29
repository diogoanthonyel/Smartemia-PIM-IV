using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Smartemia.Infrastructure.Persistencia;

#nullable disable

namespace Smartemia.Infrastructure.Persistencia.Migrations
{
    [DbContext(typeof(SmartemiaDbContext))]
    [Migration("20261110165314_CodigosDinamicos")]
    partial class CodigosDinamicos
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.23")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Smartemia.Domain.Entidades.Academia", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime?>("AprovadaEm")
                        .HasColumnType("datetime2");

                    b.Property<string>("Bairro")
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Cep")
                        .HasMaxLength(8)
                        .HasColumnType("nvarchar(8)");

                    b.Property<string>("Cidade")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Cnpj")
                        .IsRequired()
                        .HasMaxLength(14)
                        .HasColumnType("nvarchar(14)");

                    b.Property<DateTime>("CriadaEm")
                        .HasColumnType("datetime2");

                    b.Property<string>("EmailContato")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("Logradouro")
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<decimal>("MensalidadePlataforma")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<string>("MotivoRejeicao")
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<string>("Telefone")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Uf")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("nvarchar(2)");

                    b.HasKey("Id");

                    b.HasIndex("Cnpj")
                        .IsUnique();

                    b.ToTable("Academias");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Aluno", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<bool>("Ativo")
                        .HasColumnType("bit");

                    b.Property<string>("Cpf")
                        .IsRequired()
                        .HasMaxLength(11)
                        .HasColumnType("nvarchar(11)");

                    b.Property<DateTime>("CriadoEm")
                        .HasColumnType("datetime2");

                    b.Property<DateOnly?>("DataNascimento")
                        .HasColumnType("date");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<Guid>("QrToken")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Telefone")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("QrToken")
                        .IsUnique();

                    b.HasIndex("AcademiaId", "Cpf")
                        .IsUnique();

                    b.ToTable("Alunos");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Assinatura", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AlunoId")
                        .HasColumnType("int");

                    b.Property<DateTime?>("BloqueadaEm")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("CanceladaEm")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("InicioEm")
                        .HasColumnType("datetime2");

                    b.Property<string>("MotivoBloqueio")
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<int>("PlanoId")
                        .HasColumnType("int");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("PlanoId");

                    b.HasIndex("AlunoId", "Status");

                    b.ToTable("Assinaturas", t =>
                        {
                            t.HasTrigger("TR_Assinatura_Auditoria");
                        });

                    b.HasAnnotation("SqlServer:UseSqlOutputClause", false);
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Catraca", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<bool>("Ativa")
                        .HasColumnType("bit");

                    b.Property<string>("ChaveApi")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Descricao")
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.HasKey("Id");

                    b.HasIndex("AcademiaId");

                    b.HasIndex("ChaveApi")
                        .IsUnique();

                    b.HasIndex("Codigo")
                        .IsUnique();

                    b.ToTable("Catracas");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.CodigoUsado", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<long>("Id"));

                    b.Property<int>("AlunoId")
                        .HasColumnType("int");

                    b.Property<bool>("ComAmigo")
                        .HasColumnType("bit");

                    b.Property<long>("Janela")
                        .HasColumnType("bigint");

                    b.Property<DateTime>("UsadoEm")
                        .HasColumnType("datetime2");

                    b.HasKey("Id");

                    b.HasIndex("UsadoEm");

                    b.HasIndex("AlunoId", "Janela", "ComAmigo")
                        .IsUnique();

                    b.ToTable("CodigosUsados");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.FaturaPlataforma", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("Competencia")
                        .HasColumnType("date");

                    b.Property<string>("FormaPagamento")
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.Property<DateTime?>("PagaEm")
                        .HasColumnType("datetime2");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<decimal>("Valor")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateOnly>("Vencimento")
                        .HasColumnType("date");

                    b.HasKey("Id");

                    b.HasIndex("AcademiaId", "Competencia")
                        .IsUnique();

                    b.ToTable("Faturas");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Mensalidade", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AssinaturaId")
                        .HasColumnType("int");

                    b.Property<DateOnly>("Competencia")
                        .HasColumnType("date");

                    b.Property<string>("FormaPagamento")
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.Property<DateTime?>("PagaEm")
                        .HasColumnType("datetime2");

                    b.Property<int>("Status")
                        .HasColumnType("int");

                    b.Property<decimal>("Valor")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateOnly>("Vencimento")
                        .HasColumnType("date");

                    b.HasKey("Id");

                    b.HasIndex("AssinaturaId", "Competencia")
                        .IsUnique();

                    b.HasIndex("Status", "Vencimento");

                    b.ToTable("Mensalidades", t =>
                        {
                            t.HasTrigger("TR_Mensalidade_DesbloqueioAutomatico");
                        });

                    b.HasAnnotation("SqlServer:UseSqlOutputClause", false);
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Plano", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<int?>("AcessosPorSemana")
                        .HasColumnType("int");

                    b.Property<bool>("Ativo")
                        .HasColumnType("bit");

                    b.Property<string>("Descricao")
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<int>("FidelidadeMeses")
                        .HasColumnType("int");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("nvarchar(80)");

                    b.Property<bool>("PermiteAmigoTreino")
                        .HasColumnType("bit");

                    b.Property<decimal>("PrecoMensal")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.HasKey("Id");

                    b.HasIndex("AcademiaId");

                    b.ToTable("Planos");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.RegistroAcesso", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<long>("Id"));

                    b.Property<int>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<int?>("AlunoId")
                        .HasColumnType("int");

                    b.Property<int>("CatracaId")
                        .HasColumnType("int");

                    b.Property<DateTime>("DataHora")
                        .HasColumnType("datetime2");

                    b.Property<string>("Motivo")
                        .HasMaxLength(300)
                        .HasColumnType("nvarchar(300)");

                    b.Property<int>("Resultado")
                        .HasColumnType("int");

                    b.Property<int>("Sentido")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("CatracaId");

                    b.HasIndex("AcademiaId", "DataHora");

                    b.HasIndex("AlunoId", "DataHora");

                    b.ToTable("RegistrosAcesso");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Usuario", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int?>("AcademiaId")
                        .HasColumnType("int");

                    b.Property<int?>("AlunoId")
                        .HasColumnType("int");

                    b.Property<bool>("Ativo")
                        .HasColumnType("bit");

                    b.Property<DateTime>("CriadoEm")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<int>("Perfil")
                        .HasColumnType("int");

                    b.Property<string>("SenhaHash")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.HasKey("Id");

                    b.HasIndex("AcademiaId");

                    b.HasIndex("AlunoId")
                        .IsUnique()
                        .HasFilter("[AlunoId] IS NOT NULL");

                    b.HasIndex("Email")
                        .IsUnique();

                    b.ToTable("Usuarios");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Aluno", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany("Alunos")
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Academia");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Assinatura", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Aluno", "Aluno")
                        .WithMany("Assinaturas")
                        .HasForeignKey("AlunoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Smartemia.Domain.Entidades.Plano", "Plano")
                        .WithMany("Assinaturas")
                        .HasForeignKey("PlanoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Aluno");

                    b.Navigation("Plano");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Catraca", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany("Catracas")
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Academia");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.CodigoUsado", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Aluno", "Aluno")
                        .WithMany()
                        .HasForeignKey("AlunoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Aluno");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.FaturaPlataforma", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany("Faturas")
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Academia");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Mensalidade", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Assinatura", "Assinatura")
                        .WithMany("Mensalidades")
                        .HasForeignKey("AssinaturaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Assinatura");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Plano", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany("Planos")
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Academia");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.RegistroAcesso", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany()
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Smartemia.Domain.Entidades.Aluno", "Aluno")
                        .WithMany("Acessos")
                        .HasForeignKey("AlunoId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Smartemia.Domain.Entidades.Catraca", "Catraca")
                        .WithMany("Acessos")
                        .HasForeignKey("CatracaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Academia");

                    b.Navigation("Aluno");

                    b.Navigation("Catraca");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Usuario", b =>
                {
                    b.HasOne("Smartemia.Domain.Entidades.Academia", "Academia")
                        .WithMany("Usuarios")
                        .HasForeignKey("AcademiaId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("Smartemia.Domain.Entidades.Aluno", "Aluno")
                        .WithOne()
                        .HasForeignKey("Smartemia.Domain.Entidades.Usuario", "AlunoId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("Academia");

                    b.Navigation("Aluno");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Academia", b =>
                {
                    b.Navigation("Alunos");

                    b.Navigation("Catracas");

                    b.Navigation("Faturas");

                    b.Navigation("Planos");

                    b.Navigation("Usuarios");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Aluno", b =>
                {
                    b.Navigation("Acessos");

                    b.Navigation("Assinaturas");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Assinatura", b =>
                {
                    b.Navigation("Mensalidades");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Catraca", b =>
                {
                    b.Navigation("Acessos");
                });

            modelBuilder.Entity("Smartemia.Domain.Entidades.Plano", b =>
                {
                    b.Navigation("Assinaturas");
                });
#pragma warning restore 612, 618
        }
    }
}
