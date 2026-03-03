// Função global para confirmação de exclusão estilizada
async function confirmDelete(event, itemName) {
    event.preventDefault();
    const form = event.target;

    const result = await Swal.fire({
        title: 'Tem certeza?',
        text: `Deseja realmente excluir "${itemName}"? Esta ação não pode ser desfeita.`,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc3545',
        cancelButtonColor: '#6c757d',
        confirmButtonText: 'Sim, excluir!',
        cancelButtonText: 'Cancelar',
        background: '#fff',
        borderRadius: '15px'
    });

    if (result.isConfirmed) {
        form.submit();
    }
}
