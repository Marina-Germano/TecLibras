const apiAuthUrl = 'http://localhost:5079/api/auth';

document.getElementById('btn-enviar-codigo').addEventListener('click', async function() {
  const nome = document.getElementById('cad-nome').value.trim();
  const email = document.getElementById('cad-email').value;
  const perfil = document.getElementById('cad-perfil').value;
  //const nascimento = document.getElementById('cad-nascimento').value;
  const senha = document.getElementById('cad-senha').value;
  const confirmaSenha = document.getElementById('cad-confirma-senha').value;

  if (!nome || !email || !perfil || !senha || !confirmaSenha) {
    alert('Por favor, preencha todos os campos!');
    return;
  }

  if (senha.length < 6) {
    alert('A senha deve ter no mínimo 6 caracteres!');
    return;
  }
  
  if (senha !== confirmaSenha) {
    alert('As senhas não coincidem!');
    return;
  }

  try {
    const resposta = await fetch(`${apiAuthUrl}/cadastrar`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        nome: nome,
        email: email,
        senha: senha,
        confirmarSenha: confirmaSenha,
        tipoLogin: perfil // Envia 'aluno' ou 'interprete' conforme o <select id="cad-perfil">
      })
    });

    // [ADICIONADO] Lê o Result Wrapper padronizado retornado pela API ({ sucesso, mensagem, dados, erros })
    const resultado = await resposta.json();

    if (!resposta.ok || !resultado.sucesso) {
      alert(resultado.mensagem || 'Erro ao realizar o cadastro.');
      return; // Interrompe aqui para não redirecionar caso dê erro (ex: e-mail já cadastrado)
    }

    // [ALTERAÇÃO] Exibe a mensagem oficial vinda do back-end (avisando se foi para aprovação ou cadastrado direto)
    alert(resultado.mensagem);
    window.location.href = 'login.html';

  } catch (erro) {
    // [ADICIONADO] Tratamento caso a API C# esteja offline
    console.error('Erro no cadastro:', erro);
    alert('Erro ao conectar com o servidor. Verifique se a API está em execução.');
  }
});

  // Se o perfil for Intérprete, cria uma notificação pendente para o Admin
//   if (perfil === 'interprete') {
//     let pendentes = JSON.parse(localStorage.getItem('teclibras_pendentes')) || [];
    
//     // Evita solicitações duplicadas do mesmo e-mail
//     if (!pendentes.some(p => p.email === email)) {
//       pendentes.push({
//         id: Date.now(),
//         email: email,
//         perfil: 'Intérprete',
//         nascimento: nascimento,
//         data: new Date().toLocaleDateString('pt-BR')
//       });
//       localStorage.setItem('teclibras_pendentes', JSON.stringify(pendentes));
//     }
    
//     alert(`Solicitação enviada! Como o perfil é Intérprete, aguarde a aprovação do Administrador.`);
//   } else {
//     alert(`Código de verificação enviado para ${email}! Verifique sua caixa de entrada.`);
//   }

//   window.location.href = 'login.html';
// });